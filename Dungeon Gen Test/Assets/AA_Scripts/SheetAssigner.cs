using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SheetAssigner : MonoBehaviour
{
    [SerializeField]
    Texture2D[] sheetsStarting;
    [SerializeField]
    Texture2D[] sheetsNormal;
    [SerializeField]
    Texture2D[] sheetsSecret;
    [SerializeField]
    Texture2D[] sheetsTreasure;
    [SerializeField]
    Texture2D[] sheetsShop;
    [SerializeField]
    Texture2D[] sheetsBoss;//Template Pool for each room
    [SerializeField]
    GameObject RoomObj;
    public Vector2 roomDimensions = new Vector2(34 * 17, 34 * 9);
    public Vector2 gutterSize = new Vector2(34 * 9, 34 * 4); //Space between rooms
    public void Assign(Room[,] rooms)
    {
        foreach (Room room in rooms)
        {
            //skip point where there is no room
            if (room == null)
            {
                continue;
            }
            if (room.type == 0)
            {
                //pick a random index for the array
                int index = Mathf.RoundToInt(Random.value * (sheetsNormal.Length - 1));
                //find position to place room
                Vector3 pos = new Vector3(room.gridPos.x * (roomDimensions.x + gutterSize.x), room.gridPos.y * (roomDimensions.y + gutterSize.y), 0);
                RoomInstance myRoom = Instantiate(RoomObj, pos, Quaternion.identity).GetComponent<RoomInstance>();
                myRoom.Setup(sheetsNormal[index], room.gridPos, room.type, room.doorTop, room.doorBot, room.doorLeft, room.doorRight);
            }
            if (room.type == 1)
            {
                //pick a random index for the array
                int index = Mathf.RoundToInt(Random.value * (sheetsStarting.Length - 1));
                //find position to place room
                Vector3 pos = new Vector3(room.gridPos.x * (roomDimensions.x + gutterSize.x), room.gridPos.y * (roomDimensions.y + gutterSize.y), 0);
                RoomInstance myRoom = Instantiate(RoomObj, pos, Quaternion.identity).GetComponent<RoomInstance>();
                myRoom.Setup(sheetsStarting[index], room.gridPos, room.type, room.doorTop, room.doorBot, room.doorLeft, room.doorRight);
            }
            if (room.type == 2)
            {
                //pick a random index for the array
                int index = Mathf.RoundToInt(Random.value * (sheetsSecret.Length - 1));
                //find position to place room
                Vector3 pos = new Vector3(room.gridPos.x * (roomDimensions.x + gutterSize.x), room.gridPos.y * (roomDimensions.y + gutterSize.y), 0);
                RoomInstance myRoom = Instantiate(RoomObj, pos, Quaternion.identity).GetComponent<RoomInstance>();
                myRoom.Setup(sheetsSecret[index], room.gridPos, room.type, room.doorTop, room.doorBot, room.doorLeft, room.doorRight);
            }
            if (room.type == 3)
            {
                //pick a random index for the array
                int index = Mathf.RoundToInt(Random.value * (sheetsShop.Length - 1));
                //find position to place room
                Vector3 pos = new Vector3(room.gridPos.x * (roomDimensions.x + gutterSize.x), room.gridPos.y * (roomDimensions.y + gutterSize.y), 0);
                RoomInstance myRoom = Instantiate(RoomObj, pos, Quaternion.identity).GetComponent<RoomInstance>();
                myRoom.Setup(sheetsShop[index], room.gridPos, room.type, room.doorTop, room.doorBot, room.doorLeft, room.doorRight);
            }
            if (room.type == 4)
            {
                //pick a random index for the array
                int index = Mathf.RoundToInt(Random.value * (sheetsTreasure.Length - 1));
                //find position to place room
                Vector3 pos = new Vector3(room.gridPos.x * (roomDimensions.x + gutterSize.x), room.gridPos.y * (roomDimensions.y + gutterSize.y), 0);
                RoomInstance myRoom = Instantiate(RoomObj, pos, Quaternion.identity).GetComponent<RoomInstance>();
                myRoom.Setup(sheetsTreasure[index], room.gridPos, room.type, room.doorTop, room.doorBot, room.doorLeft, room.doorRight);
            }
            if (room.type == 5)
            {
                //pick a random index for the array
                int index = Mathf.RoundToInt(Random.value * (sheetsBoss.Length - 1));
                //find position to place room
                Vector3 pos = new Vector3(room.gridPos.x * (roomDimensions.x + gutterSize.x), room.gridPos.y * (roomDimensions.y + gutterSize.y), 0);
                RoomInstance myRoom = Instantiate(RoomObj, pos, Quaternion.identity).GetComponent<RoomInstance>();
                myRoom.Setup(sheetsBoss[index], room.gridPos, room.type, room.doorTop, room.doorBot, room.doorLeft, room.doorRight);
            }
        }
    }
}
