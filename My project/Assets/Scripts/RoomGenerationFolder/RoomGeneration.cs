using System.Collections.Generic;
using UnityEngine;

public class RoomGeneration : MonoBehaviour
{
    Room r = new Room();
    public int totalRooms;
    private int currentRoom;
    private List<Room> roomList = new List<Room>();
    

    void Update()
    {
        Random.Range(1, 10);
        for(int i = 0; i < totalRooms; i++)
        {
            roomList.Add(r);
        }
    }

}