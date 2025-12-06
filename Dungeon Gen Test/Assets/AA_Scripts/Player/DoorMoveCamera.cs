using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.Globalization;
using System.IO.Pipes;
using System.Threading.Tasks;


public class DoorMoveCamera : MonoBehaviour
{
    private Vector2 currentPos = new Vector2(0f, 0f);
    string search = "Tako";
    private GameObject[] doorsTop;
    private GameObject[] rooms;
    public GameObject sinalisador;
    public Camera mainCamera;
    public Camera mapCamera;
    Vector3 moveJump = Vector2.zero;
    float horMove, vertMove;
    int gridSizeX, gridSizeY;
    Vector2 currentRoom;
    Vector2 floorSize = new Vector2(4, 4);
    int takosKilled = 0;
    private void Start()
    {
        SheetAssigner SA = FindObjectOfType<SheetAssigner>();//getting the room/gutter size so that if i change the size don't need to worry about coming here again
        Vector2 tempJump = SA.roomDimensions + SA.gutterSize;
        moveJump = new Vector3(tempJump.x, tempJump.y, 0); //distance between rooms: to be used for movement~
        Vector3 tempPos = mainCamera.transform.position;
        currentRoom = new Vector2(0, 0);
        gridSizeX = Mathf.RoundToInt(floorSize.x); //half-extents
        gridSizeY = Mathf.RoundToInt(floorSize.y);
        DetectEnemyInNewRoom();
        DetectBossInNewRoom();
        DetectShopNewRoom();
    }

    public void DetectBossInCurrentRoom()
    {
        GameObject[] gos;
        gos = GameObject.FindGameObjectsWithTag("Boss");
        if (gos.Length == 1)
        {
            OpenDoorsInCurrentRoom();
        }
    }

    public void DetectEnemyInCurrentRoom()
    {
        int cont = 0;
        GameObject[] gos;
        gos = GameObject.FindGameObjectsWithTag(search);
        Vector3 position = transform.position;
        foreach (GameObject go in gos)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();
            Vector3 diff = go.transform.position - position;
            float curDistance = diff.sqrMagnitude;
            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                cont++;
                if (go.GetComponent<Animator>() != null)
                {
                    go.GetComponent<Animator>().enabled = true;
                }
            }
            else
            {
                if (go.GetComponent<Animator>() != null)
                {
                    go.GetComponent<Animator>().enabled = false;
                }
            }
        }
        if (cont == 1)
        {
            OpenDoorsInCurrentRoom();
        }
    }




    public void DetectShopNewRoom()
    {
        GameObject shop;
        shop = GameObject.FindGameObjectWithTag("Shop");
        Vector3 position = transform.position;
        Rigidbody rb;
        rb = shop.GetComponent<Rigidbody>();
        Vector3 diff = shop.transform.position - position;
        float curDistance = diff.sqrMagnitude;
        if (Mathf.Abs(shop.transform.position.x - transform.position.x) < 560 && Mathf.Abs(shop.transform.position.y - transform.position.y) < 280)
        {
            GameObject[] gos;
            gos = GameObject.FindGameObjectsWithTag("ItemTxt");
            foreach (GameObject go in gos)
            {
                Vector3 normalScale = new Vector3(0.9f, 0.9f, 1f);
                TMP_Text priceTxt;
                priceTxt = go.GetComponent<TMP_Text>();
                priceTxt.transform.localScale = normalScale;
            }
        }
        else
        {
            GameObject[] gos;
            gos = GameObject.FindGameObjectsWithTag("ItemTxt");
            foreach (GameObject go in gos)
            {
                Vector3 mini = new Vector3(0f, 0f, 0f);
                TMP_Text priceTxt;
                priceTxt = go.GetComponent<TMP_Text>();
                priceTxt.transform.localScale = mini;
            }
        }
    }



    public void DetectEnemyInNewRoom()
    {
        int cont = 0;
        GameObject[] gos;
        gos = GameObject.FindGameObjectsWithTag(search);
        Vector3 position = transform.position;
        foreach (GameObject go in gos)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();
            Vector3 diff = go.transform.position - position;
            float curDistance = diff.sqrMagnitude;
            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                cont++;
                if (go.GetComponent<Animator>() != null)
                {
                    go.GetComponent<Animator>().enabled = true;
                }
            }
            else
            {
                if (go.GetComponent<Animator>() != null)
                {
                    go.GetComponent<Animator>().enabled = false;
                }
            }
        }
        if (cont > 0)
        {
            CloseDoorsInNewRoom();
        }
    }
    public void DetectBossInNewRoom()
    {
        int cont = 0;
        GameObject[] gos;
        gos = GameObject.FindGameObjectsWithTag("Boss");
        Vector3 position = transform.position;
        foreach (GameObject go in gos)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();
            Vector3 diff = go.transform.position - position;
            float curDistance = diff.sqrMagnitude;
            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                cont++;
                if (go.GetComponent<Animator>() != null)
                {
                    go.GetComponent<Animator>().enabled = true;
                }
            }
            else
            {
                if (go.GetComponent<Animator>() != null)
                {
                    go.GetComponent<Animator>().enabled = false;
                }
            }
        }
        if (cont > 0)
        {
            CloseDoorsInNewRoom();
        }
    }


    void CloseDoorsInNewRoom()
    {
        //Busca as portas da sala para onde o jogador vai e conforme houver ou não inimigos liga ou desliga o isTrigger das portas
        //Porta de cima
        GameObject[] cima;
        cima = GameObject.FindGameObjectsWithTag("doorTop");
        foreach (GameObject go in cima)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = false;
            }
        }
        //Porta de baixo
        GameObject[] baixo;
        baixo = GameObject.FindGameObjectsWithTag("doorBot");
        foreach (GameObject go in baixo)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = false;
            }
        }

        //Porta da esquerda
        GameObject[] esquerda;
        esquerda = GameObject.FindGameObjectsWithTag("doorLeft");
        foreach (GameObject go in esquerda)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = false;
            }
        }

        //Porta da esquerda
        GameObject[] direita;
        direita = GameObject.FindGameObjectsWithTag("doorRight");
        foreach (GameObject go in direita)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = false;
            }
        }
    }

    void OpenDoorsInCurrentRoom()
    {
        //Busca as portas da sala para onde o jogador vai e conforme houver ou não inimigos liga ou desliga o isTrigger das portas
        //Porta de cima
        GameObject[] cima;
        cima = GameObject.FindGameObjectsWithTag("doorTop");
        foreach (GameObject go in cima)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = true;
            }
        }
        //Porta de baixo
        GameObject[] baixo;
        baixo = GameObject.FindGameObjectsWithTag("doorBot");
        foreach (GameObject go in baixo)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = true;
            }
        }

        //Porta da esquerda
        GameObject[] esquerda;
        esquerda = GameObject.FindGameObjectsWithTag("doorLeft");
        foreach (GameObject go in esquerda)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = true;
            }
        }

        //Porta da esquerda
        GameObject[] direita;
        direita = GameObject.FindGameObjectsWithTag("doorRight");
        foreach (GameObject go in direita)
        {
            Rigidbody rb;
            rb = go.GetComponent<Rigidbody>();

            if (Mathf.Abs(go.transform.position.x - transform.position.x) < 560 && Mathf.Abs(go.transform.position.y - transform.position.y) < 280)
            {
                BoxCollider box;
                box = go.GetComponent<BoxCollider>();
                box.isTrigger = true;
            }
        }
    }


    public void MoveMainCameraUp()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos += Vector3.up * moveJump.y;
        mainCamera.transform.position = tempPos;
    }
    public void MoveMainCameraDown()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos += Vector3.down * moveJump.y;
        mainCamera.transform.position = tempPos;
    }
    public void MoveMainCameraLeft()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos += Vector3.left * moveJump.x;
        mainCamera.transform.position = tempPos;

    }
    public void MoveMainCameraRight()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos += Vector3.right * moveJump.x;
        mainCamera.transform.position = tempPos;
    }


    public void MovePlayerUp()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos.z = 0;
        tempPos.y -= (34 * 3) - 10;
        transform.position = tempPos;
    }
    public void MovePlayerDown()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos.z = 0;
        tempPos.y += (34 * 3) - 10;
        transform.position = tempPos;
    }
    public void MovePlayerLeft()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos.z = 0;
        tempPos.y -= 17;
        tempPos.x += (34 * 7) - 10;
        transform.position = tempPos;
    }
    public void MovePlayerRight()
    {
        Vector3 tempPos = mainCamera.transform.position;
        tempPos.z = 0;
        tempPos.y -= 17;
        tempPos.x -= (34 * 7) - 10;
        transform.position = tempPos;
    }


    public void MoveMapCameraUp()
    {
        Vector3 tempPos = mapCamera.transform.position;
        tempPos.y += 0.3f;
        mapCamera.transform.position = tempPos;
        tempPos.z = 0;
        sinalisador.transform.position = tempPos;
        currentPos = new Vector2(currentPos.x, currentPos.y + 3f);
    }
    public void MoveMapCameraDown()
    {
        Vector3 tempPos = mapCamera.transform.position;
        tempPos.y -= 0.3f;
        mapCamera.transform.position = tempPos;
        tempPos.z = 0;
        sinalisador.transform.position = tempPos;
        currentPos = new Vector2(currentPos.x, currentPos.y - 3f);
    }
    public void MoveMapCameraLeft()
    {
        Vector3 tempPos = mapCamera.transform.position;
        tempPos.x -= 0.3f;
        mapCamera.transform.position = tempPos;
        tempPos.z = 0;
        sinalisador.transform.position = tempPos;
        currentPos = new Vector2(currentPos.x - 3f, currentPos.y);
    }
    public void MoveMapCameraRight()
    {
        Vector3 tempPos = mapCamera.transform.position;
        tempPos.x += 0.3f;
        mapCamera.transform.position = tempPos;
        tempPos.z = 0;
        sinalisador.transform.position = tempPos;
        currentPos = new Vector2(currentPos.x + 3f, currentPos.y);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "doorTop")
        {
            MoveMainCameraUp();
            MovePlayerUp();
            DetectEnemyInNewRoom();
            DetectBossInNewRoom();
            MoveMapCameraUp();
            VisitRooms();
            DetectShopNewRoom();
        }
        if (other.gameObject.tag == "doorBot")
        {
            MoveMainCameraDown();
            MovePlayerDown();
            DetectEnemyInNewRoom();
            DetectBossInNewRoom();
            MoveMapCameraDown();
            VisitRooms();
            DetectShopNewRoom();
        }
        if (other.gameObject.tag == "doorLeft")
        {
            MoveMainCameraLeft();
            MovePlayerLeft();
            DetectEnemyInNewRoom();
            DetectBossInNewRoom();
            MoveMapCameraLeft();
            VisitRooms();
            DetectShopNewRoom();
        }
        if (other.gameObject.tag == "doorRight")
        {
            MoveMainCameraRight();
            MovePlayerRight();
            DetectEnemyInNewRoom();
            DetectBossInNewRoom();
            MoveMapCameraRight();
            VisitRooms();
            DetectShopNewRoom();
        }
    }


    void VisitRooms()
    {
        GameObject[] rooms;
        rooms = GameObject.FindGameObjectsWithTag("RoomMap");
        foreach (GameObject map in rooms)
        {
            SpriteRenderer sr;
            sr = map.GetComponent<SpriteRenderer>();
            MapSpriteSelector mapa;
            mapa = map.GetComponent<MapSpriteSelector>();
            if (!mapa.visited)
            {

                Vector2 salaJogo = new Vector2(map.transform.position.x, map.transform.position.y);
                salaJogo.x = Mathf.Round(salaJogo.x * 100f) / 100f;
                salaJogo.x = (float)Math.Truncate(salaJogo.x * 10f);
                salaJogo.y = Mathf.Round(salaJogo.y * 100f) / 100f;
                salaJogo.y = (float)Math.Truncate(salaJogo.y * 10f);
                if (salaJogo.x % 3 != 0 && salaJogo.x > 0)
                {
                    salaJogo.x++;
                }
                if (salaJogo.x % 3 != 0 && salaJogo.x < 0)
                {
                    salaJogo.x--;
                }
                if (salaJogo.y % 3 != 0)
                {
                    salaJogo.y++;
                }
                if (salaJogo.y % 3 != 0 && salaJogo.y < 0)
                {
                    salaJogo.y -= 2;
                }
                if (salaJogo.x == currentPos.x && salaJogo.y == currentPos.y)
                {
                    mapa.visited = true;
                    sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 100f);
                }
            }
        }

    }
}