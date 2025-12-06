using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomInstance : MonoBehaviour
{
    public Texture2D tex;
    [HideInInspector]
    public Vector2 gridPos;
    public int type; // 0: normal, 1: enter
    [HideInInspector]
    public bool doorTop, doorBot, doorLeft, doorRight;
    [SerializeField]
    GameObject doorU, doorD, doorL, doorR, doorWall, wallLeft, wallRight;
    [SerializeField]
    ColorToGameObject[] mappings;
    float tileSize = 34;
    Vector2 roomSizeInTiles = new Vector2(9, 17);
    public void Setup(Texture2D _tex, Vector2 _gridPos, int _type, bool _doorTop, bool _doorBot, bool _doorLeft, bool _doorRight)
    {
        tex = _tex;
        gridPos = _gridPos;
        type = _type;
        doorTop = _doorTop;
        doorBot = _doorBot;
        doorLeft = _doorLeft;
        doorRight = _doorRight;
        MakeDoors();
        GenerateRoomTiles();
    }
    void MakeDoors()
    {
        // get position then spawn
        //top door
        Vector3 spawnPos = transform.position + Vector3.up * (roomSizeInTiles.y / 4 * tileSize) - Vector3.up * (tileSize / 4);
        if (doorTop)
        {
            GameObject door = Instantiate(doorU, spawnPos, Quaternion.identity);
            door.transform.parent = transform;
            door.tag = "doorTop";
        }
        else
        {
            Instantiate(doorWall, spawnPos, Quaternion.identity).transform.parent = transform;
        }

        //PlaceDoor(spawnPos, doorTop, doorU);


        //bottom door
        spawnPos = transform.position + Vector3.down * (roomSizeInTiles.y / 4 * tileSize) - Vector3.down * (tileSize / 4);
        if (doorBot)
        {
            GameObject door = Instantiate(doorD, spawnPos, Quaternion.identity);
            door.transform.parent = transform;
            door.tag = "doorBot";
        }
        else
        {
            Instantiate(doorWall, spawnPos, Quaternion.identity).transform.parent = transform;
        }


        //right door
        spawnPos = transform.position + Vector3.right * (roomSizeInTiles.x * tileSize) - Vector3.right * (tileSize);
        if (doorRight)
        {
            GameObject door = Instantiate(doorR, spawnPos, Quaternion.identity);
            door.transform.parent = transform;
            door.tag = "doorRight";
        }
        else
        {
            Instantiate(wallRight, spawnPos, Quaternion.identity).transform.parent = transform;
        }
        spawnPos = transform.position + Vector3.left * (roomSizeInTiles.x * tileSize) - Vector3.left * (tileSize);
        if (doorLeft)
        {
            GameObject door = Instantiate(doorL, spawnPos, Quaternion.identity);
            door.transform.parent = transform;
            door.tag = "doorLeft";
        }
        else
        {
            Instantiate(wallLeft, spawnPos, Quaternion.identity).transform.parent = transform;
        }
    }
    void PlaceDoorUpDown(Vector3 spawnPos, bool door, GameObject doorSpawn)
    {
        // check whether its a door or wall, then spawn
        if (door)
        {
            Instantiate(doorSpawn, spawnPos, Quaternion.identity).transform.parent = transform;
        }
        else
        {
            Instantiate(doorWall, spawnPos, Quaternion.identity).transform.parent = transform;
        }
    }

    void GenerateRoomTiles()
    {
        //loop through every pixel of the texture
        for (int x = 0; x < tex.width; x++)
        {
            for (int y = 0; y < tex.height; y++)
            {
                GenerateTile(x, y);
            }
        }
    }
    void GenerateTile(int x, int y)
    {
        Color pixelColor = tex.GetPixel(x, y);
        //skip clear spaces in texture
        if (pixelColor.a == 0)
        {
            return;
        }
        //find the color to math the pixel
        foreach (ColorToGameObject mapping in mappings)
        {
            if (mapping.color.Equals(pixelColor))
            {
                Vector3 spawnPos = positionFromTileGrid(x, y);
                Instantiate(mapping.prefab, spawnPos, Quaternion.identity).transform.parent = this.transform;
            }
        }
    }
    Vector3 positionFromTileGrid(int x, int y)
    {
        Vector3 ret;
        //find difference between the corner of the texture and the center of this object
        Vector3 offset = new Vector3((-roomSizeInTiles.x + 1) * tileSize, (roomSizeInTiles.y / 4) * tileSize - (tileSize / 4), 0);
        //find scaled up position at the offset
        ret = new Vector3(tileSize * (float)x, -tileSize * (float)y, 0) + offset + transform.position;
        return ret;
    }
}
