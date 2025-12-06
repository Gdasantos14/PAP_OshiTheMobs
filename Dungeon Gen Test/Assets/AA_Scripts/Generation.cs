using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;

public class Generation : MonoBehaviour
{

    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }


    Vector2 floorSize = new Vector2(4, 4); //esta em half extents, é a grelha q representa o mundo e o num maximo de salas, um 4,4 sao 8*8 ou seja 64 salas
    Room[,] rooms;
    List<Vector2> deadEnds = new List<Vector2>();
    List<Vector2> possibleSecretRooms = new List<Vector2>();
    List<Vector2> takenPositions = new List<Vector2>(); // usar a List e nao o vector ja criada para podermos usar o metodo Contains
                                                        // para ver se as salas ja estao ocupadas
    int gridSizeX, gridSizeY;
    public GameObject roomWhiteObj;
    public Transform mapRoot;
    [SerializeField]
    int numberOfRooms;
    int currentFloor;
    void Awake()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT * FROM Characters WHERE active = 1";
        IDataReader reader = cmnd.ExecuteReader();
        if (reader[0].ToString() == "1")
        {
            GameObject Ame = GameObject.Find("Ame");
            Destroy(Ame);
        }
        else
        {
            GameObject Botan = GameObject.Find("Botan");
            Destroy(Botan);
        }


        currentFloor = SceneManager.GetActiveScene().buildIndex - 2;
        numberOfRooms = numberOfRooms + Mathf.RoundToInt((3.33f * currentFloor));
        if (numberOfRooms >= (floorSize.x * 2) * (floorSize.y * 2))
        { // make sure we dont try to make more rooms than can fit in our grid
            numberOfRooms = Mathf.RoundToInt((floorSize.x * 2) * (floorSize.y * 2));
        }
        gridSizeX = Mathf.RoundToInt(floorSize.x); //note: these are half-extents
        gridSizeY = Mathf.RoundToInt(floorSize.y);
        CreateRooms(); //lays out the actual map
        SetRoomDoors(); //assigns the doors where rooms would connect
        CheckForSecretRoom();
        SetSecretRoomDoors();
        DefineDeadEnds();
        SpecialRooms();
        DrawMap(); //instantiates objects to make up a map
        GetComponent<SheetAssigner>().Assign(rooms); //passes room info to another script which handles generatating the level geometry
    }
    private void Start()
    {
        HideMap();
    }
    void CreateRooms()
    {
        //setup
        rooms = new Room[gridSizeX * 2, gridSizeY * 2];//uso o *2 pq esta em half extents
        rooms[gridSizeX, gridSizeY] = new Room(Vector2.zero, 1);//cria a posicao inicial no 0, recebe os parametros da posicao e do tipo de sala
        takenPositions.Insert(0, Vector2.zero);//adiciona na lista
        Vector2 checkPos = Vector2.zero;


        //variaveis para modificar as probablidades de se criar novos ramos ao fazer o mapa
        float randomCompare = 0.2f, randomCompareStart = 0.2f, randomCompareEnd = 0.01f;
        float randomPerc = 0.0f;
        //Valores sempre sujeitos a mudancas para reajustar a aparencia mais provavel do mapa


        //Adicionar as salas
        for (int i = 0; i < numberOfRooms - 1; i++)
        {
            randomPerc = ((float)i) / (((float)numberOfRooms - 1));// ver quantos faltam para preencher o maximo
            randomCompare = Mathf.Lerp(randomCompareStart, randomCompareEnd, randomPerc);/* rand anda entre 0 e 1 e cerve como % para ver um valor entre o inicio e o fim
            como o randPerc E o numero q falta oq acontece eq quao mais ja se expandiu menos chance havera de criar mais ramos
            para haver mais corredores com Deadends*/


            //pega em alguma sala
            checkPos = NewPosition();
            //test new position
            if (NumVizinhos(checkPos, takenPositions) > 1 && Random.value > randomCompare)//faz verificacoes para ver se calha na probabilidade para dar branch out 
            {
                int iterations = 0;
                do
                {
                    checkPos = SelectiveNewPosition(); //procura posicao
                    iterations++;
                } while (NumVizinhos(checkPos, takenPositions) > 1 && iterations < 100);// so 1 vizinho
            }


            //Coloca a posicao e depois ocupa o seu lugar no vetor das posicoes ocupadas
            rooms[(int)checkPos.x + gridSizeX, (int)checkPos.y + gridSizeY] = new Room(checkPos, 0);
            takenPositions.Insert(0, checkPos);
        }
    }
    Vector2 NewPosition()//Uma posicao e valida quando esta adjacente a outra q ja existe e nao passa do limite
    {
        int x = 0, y = 0;
        Vector2 checkingPos = Vector2.zero;
        do
        {
            int index = Mathf.RoundToInt(Random.value * (takenPositions.Count - 1)); // escolhe um quarto qualquer ja existente
            x = (int)takenPositions[index].x;//pega no seu x e y
            y = (int)takenPositions[index].y;
            bool UpDown = (Random.value < 0.5f);//escolhe se vai para cima baixo esquerda ou direita
            bool positive = (Random.value < 0.5f);//pick whether to be positive or negative on that axis
            if (UpDown)
            { //com os bools anteriores escolhe a posicao
                if (positive)
                {
                    y += 1;
                }
                else
                {
                    y -= 1;
                }
            }
            else
            {
                if (positive)
                {
                    x += 1;
                }
                else
                {
                    x -= 1;
                }
            }
            checkingPos = new Vector2(x, y);
        } while (takenPositions.Contains(checkingPos) || x >= gridSizeX || x < -gridSizeX || y >= gridSizeY || y < -gridSizeY);//verifica se a posicao e valida
        return checkingPos;
    }
    Vector2 SelectiveNewPosition()
    {  // metodo diferencia-se do outro pelos seguintes comentarios
        int index = 0, inc = 0;
        int x = 0, y = 0;
        Vector2 checkingPos = Vector2.zero;
        do
        {
            inc = 0;
            do
            {
                //Ao contrario de pegarmos num quarto e vermos em q espaço livre se pode encaixar, vemos uma sala q apenas tenha 1 vizinho
                //Assim eq aumentamos as chances de fazer ramos
                index = Mathf.RoundToInt(Random.value * (takenPositions.Count - 1));
                inc++;
            } while (NumVizinhos(takenPositions[index], takenPositions) > 1 && inc < 100);
            x = (int)takenPositions[index].x;
            y = (int)takenPositions[index].y;
            bool UpDown = (Random.value < 0.5f);
            bool positive = (Random.value < 0.5f);
            if (UpDown)
            {
                if (positive)
                {
                    y += 1;
                }
                else
                {
                    y -= 1;
                }
            }
            else
            {
                if (positive)
                {
                    x += 1;
                }
                else
                {
                    x -= 1;
                }
            }
            checkingPos = new Vector2(x, y);
        } while (takenPositions.Contains(checkingPos) || x >= gridSizeX || x < -gridSizeX || y >= gridSizeY || y < -gridSizeY);
        return checkingPos;
    }
    int NumVizinhos(Vector2 checkingPos, List<Vector2> usedPositions)
    {
        int cont = 0; //começa no 0 e acrescenta 1 por cada vizinho
        if (usedPositions.Contains(checkingPos + Vector2.right))
        {
            cont++;
        }
        if (usedPositions.Contains(checkingPos + Vector2.left))
        {
            cont++;
        }
        if (usedPositions.Contains(checkingPos + Vector2.up))
        {
            cont++;
        }
        if (usedPositions.Contains(checkingPos + Vector2.down))
        {
            cont++;
        }
        return cont;
    }
    void DrawMap()
    {
        int cont = 0;
        foreach (Room room in rooms)
        {
            if (room == null)
            {
                continue; //skip where there is no room
            }
            cont++;
            // Debug.Log(cont);
            Vector2 drawPos = room.gridPos;
            drawPos.x *= 0.3f;//aspect ratio of map sprite
            drawPos.y *= 0.3f;
            //create map obj and assign its variables
            MapSpriteSelector mapper = Object.Instantiate(roomWhiteObj, drawPos, Quaternion.identity).GetComponent<MapSpriteSelector>();
            mapper.type = room.type;
            mapper.up = room.doorTop;
            mapper.down = room.doorBot;
            mapper.right = room.doorRight;
            mapper.left = room.doorLeft;
            mapper.gameObject.transform.parent = mapRoot;
            mapper.Taiko();
        }
    }
    void SetRoomDoors()
    {
        for (int x = 0; x < ((gridSizeX * 2)); x++)//verifica todas as posicoes do vetor
        {
            for (int y = 0; y < ((gridSizeY * 2)); y++)
            {
                if (rooms[x, y] == null)//da skip ao resto do codigo caso nao haja sala nessa posicao
                {
                    continue;
                }
                Vector2 gridPosition = new Vector2(x, y);
                if (y - 1 < 0)
                { //check above
                    rooms[x, y].doorBot = false;
                }
                else
                {
                    rooms[x, y].doorBot = (rooms[x, y - 1] != null);
                }
                if (y + 1 >= gridSizeY * 2)
                { //check bellow
                    rooms[x, y].doorTop = false;
                }
                else
                {
                    rooms[x, y].doorTop = (rooms[x, y + 1] != null);
                }
                if (x - 1 < 0)
                { //check left
                    rooms[x, y].doorLeft = false;
                }
                else
                {
                    rooms[x, y].doorLeft = (rooms[x - 1, y] != null);
                }
                if (x + 1 >= gridSizeX * 2)
                { //check right
                    rooms[x, y].doorRight = false;
                }
                else
                {
                    rooms[x, y].doorRight = (rooms[x + 1, y] != null);
                }
            }
        }
    }
    void SetSecretRoomDoors()
    {
        for (int x = 0; x < ((gridSizeX * 2)); x++)//verifica todas as posicoes do vetor
        {
            for (int y = 0; y < ((gridSizeY * 2)); y++)
            {
                if (rooms[x, y] == null)//da skip ao resto do codigo caso nao seja secret Room
                {
                    continue;
                }
                if (rooms[x, y].type != 2)//da skip ao resto do codigo caso nao seja secret Room
                {
                    continue;
                }
                Vector2 gridPosition = new Vector2(x, y);
                if (y - 1 < 0)
                { //check above
                    rooms[x, y].doorBot = false;
                }
                else
                {
                    rooms[x, y].doorBot = (rooms[x, y - 1] != null);
                }
                if (y + 1 >= gridSizeY * 2)
                { //check bellow
                    rooms[x, y].doorTop = false;
                }
                else
                {
                    rooms[x, y].doorTop = (rooms[x, y + 1] != null);
                }
                if (x - 1 < 0)
                { //check left
                    rooms[x, y].doorLeft = false;
                }
                else
                {
                    rooms[x, y].doorLeft = (rooms[x - 1, y] != null);
                }
                if (x + 1 >= gridSizeX * 2)
                { //check right
                    rooms[x, y].doorRight = false;
                }
                else
                {
                    rooms[x, y].doorRight = (rooms[x + 1, y] != null);
                }
            }
        }
    }
    void CheckForSecretRoom()
    {

        // Use the gridSizeX and gridSizeY variables in the loop conditions
        for (int x = 0; x < gridSizeX * 2; x++)
        {
            for (int y = 0; y < gridSizeY * 2; y++)
            {
                // Use the copied matrix to verify if the position is valid for a secret room
                if (rooms[x, y] == null && NumVizinhos(new Vector2(x - floorSize.x, y - floorSize.y), takenPositions) >= 2)
                {
                    //Check if the position already has a room
                    if (rooms[x, y] == null && !takenPositions.Contains(new Vector2(x - floorSize.x, y - floorSize.y)))
                    {
                        //rooms[(int)checkPos.x + gridSizeX, (int)checkPos.y + gridSizeY] = new Room(checkPos, 0);
                        Vector2 pos = new Vector2(x, y);
                        possibleSecretRooms.Add(pos);
                        rooms[x, y] = new Room(new Vector2(x - floorSize.x, y - floorSize.y), 2);
                    }
                }
            }
        }
    }

    void SpecialRooms()
    {
        var roomsCopy = rooms.Clone() as Room[,];
        var cont = 0;
        // Use the gridSizeX and gridSizeY variables in the loop conditions

        for (int x = 0; x < gridSizeX * 2; x++)
        {
            for (int y = 0; y < gridSizeY * 2; y++)
            {
                // Use the copied matrix to verify if the position is valid for a secret room
                if (roomsCopy[x, y] != null && NumVizinhos(new Vector2(x - floorSize.x, y - floorSize.y), takenPositions) == 1 && roomsCopy[x, y].type != 1)
                {
                    cont++;
                    if (cont == 1)
                    {
                        rooms[x, y].type = 3;
                    }
                    if (cont == 2)
                    {
                        rooms[x, y].type = 4;
                    }
                    if (cont == 3)
                    {
                        rooms[x, y].type = 5;
                    }
                }
            }
        }
    }
    void DefineDeadEnds()
    {
        for (int i = 0; i < takenPositions.Count; i++)
        {
            Vector2 pos = takenPositions[i];
            int numNeighbors = NumVizinhos(pos, takenPositions);
            Room room = rooms[(int)pos.x + gridSizeX, (int)pos.y + gridSizeY];
            if (numNeighbors == 1 && room.type != 1 && room.type != 3)
            {
                deadEnds.Add(pos);
            }
        }
        if (deadEnds.Count < 3)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    void HideMap()
    {
        GameObject[] rooms;
        rooms = GameObject.FindGameObjectsWithTag("RoomMap");
        foreach (GameObject map in rooms)
        {
            SpriteRenderer sr;
            MapSpriteSelector mapa;
            sr = map.GetComponent<SpriteRenderer>();
            mapa = map.GetComponent<MapSpriteSelector>();
            if (mapa.type != 1)
            {
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0f);
            }
        }
    }
}