
using System.Collections.Generic;
using UnityEngine;

public class RoomGeneration : MonoBehaviour
{
    public Room[] roomPrefabs;
    public int totalRooms = 10;
    public Room starterRoom;
    public Transform player;

    [Header("Room Loading")]
    public int roomsBehind = 3;
    public int roomsAhead = 3;

    private List<Room> roomList = new List<Room>();
    private Transform lastUsedConnector;
    private int currentRoomIndex = 0;

    private class RoomConnection
    {
        public Transform connector;
        public int fromRoomIndex;
        public int toRoomIndex;
    }

    private List<RoomConnection> roomConnections =
        new List<RoomConnection>();

    void Start()
    {
        if (starterRoom == null || roomPrefabs.Length == 0)
        {
            Debug.LogError("Assign a starter room and room prefabs!");
            return;
        }

        roomList.Add(starterRoom);

        GenerateRooms();
        UpdateLoadedRooms();
    }

    void Update()
    {
        CheckRoomTransitions();
    }

    private void GenerateRooms()
    {
        Room previousRoom = starterRoom;

        for (int i = 0; i < totalRooms; i++)
        {
            Room prefab = roomPrefabs[
                Random.Range(0, roomPrefabs.Length)
            ];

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
                rotationOffset * newRoom.transform.rotation;

            Vector3 positionOffset =
                previousConnector.position -
                newConnector.position;

            newRoom.transform.position += positionOffset;

            // Record the connection between these two rooms.
            int previousIndex = roomList.Count - 1;

            roomConnections.Add(new RoomConnection
            {
                connector = previousConnector,
                fromRoomIndex = previousIndex,
                toRoomIndex = previousIndex + 1
            });

            lastUsedConnector = newConnector;
            previousRoom = newRoom;

            roomList.Add(newRoom);
        }
    }

    private void CheckRoomTransitions()
    {
        if (player == null)
            return;

        foreach (RoomConnection connection in roomConnections)
        {
            if (connection.connector == null)
                continue;

            // Positive = outside the room the connector belongs to.
            float distance = Vector3.Dot(
                player.position - connection.connector.position,
                connection.connector.forward
            );

            // Player crossed forward into the next room.
            if (currentRoomIndex == connection.fromRoomIndex
                && distance > 0.25f)
            {
                currentRoomIndex = connection.toRoomIndex;
                UpdateLoadedRooms();
                return;
            }

            // Player crossed backward into the previous room.
            if (currentRoomIndex == connection.toRoomIndex
                && distance < -0.25f)
            {
                currentRoomIndex = connection.fromRoomIndex;
                UpdateLoadedRooms();
                return;
            }
        }
    }

    private void UpdateLoadedRooms()
    {
        for (int i = 0; i < roomList.Count; i++)
        {
            bool shouldBeActive =
                i >= currentRoomIndex - roomsBehind &&
                i <= currentRoomIndex + roomsAhead;

            if (roomList[i] != null &&
                roomList[i].gameObject.activeSelf != shouldBeActive)
            {
                roomList[i].gameObject.SetActive(shouldBeActive);
            }
        }
    }
}
