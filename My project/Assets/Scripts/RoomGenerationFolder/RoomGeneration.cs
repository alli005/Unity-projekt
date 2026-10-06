using System.Collections.Generic;
using UnityEngine;

public class RoomGeneration : MonoBehaviour
{
    public Room[] roomPrefabs;
    public int totalRooms = 10;
    private List<Room> roomList = new List<Room>();
    private Transform lastUsedConnector;
    public Room starterRoom;

    void Start()
    {
        GenerateRooms();
    }

    private void GenerateRooms()
    {
        Room previousRoom = starterRoom;

        for (int i = 0; i < totalRooms; i++)
        {
            Room prefab = roomPrefabs[Random.Range(0, roomPrefabs.Length)];

            Room newRoom = Instantiate(prefab);

            Transform previousConnector =
                previousRoom.GetRandomConnector(lastUsedConnector);

            Transform newConnector =
                newRoom.GetRandomConnector();

            Quaternion targetRotation =
                Quaternion.LookRotation(
                    -previousConnector.forward,
                    previousConnector.up
                );

            Quaternion rotationOffset =
                targetRotation *
                Quaternion.Inverse(newConnector.rotation);

            newRoom.transform.rotation =
                rotationOffset *
                newRoom.transform.rotation;

            Vector3 positionOffset =
                previousConnector.position -
                newConnector.position;

            newRoom.transform.position += positionOffset;

            // Remember the connector used on the new room.
            lastUsedConnector = newConnector;

            // IMPORTANT:
            // The new room is now the previous room.
            previousRoom = newRoom;

            roomList.Add(newRoom);
        }
    }
}
