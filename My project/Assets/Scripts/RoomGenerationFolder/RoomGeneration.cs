
using System.Collections.Generic;
using UnityEngine;

public class RoomGeneration : MonoBehaviour
{
    [Header("Room Prefabs")]
    public Room[] roomPrefabs;
    public Room[] specialRoomPrefabs;

    [Tooltip("Number of rooms generated after the starter room.")]
    public int totalRooms = 10;

    public Room starterRoom;
    public Transform player;

    [Header("Special Rooms")]
    public int specialRoomInterval = 10;

    [Header("Room Loading")]
    public int roomsBehind = 3;
    public int roomsAhead = 3;

    public List<Room> roomList = new List<Room>();

    public int currentRoomIndex = 0;


    private class RoomConnection
    {
        public Transform connector;
        public int fromRoomIndex;
        public int toRoomIndex;
    }

    private List<RoomConnection> roomConnections =
    new List<RoomConnection>();

    private Room lastSpecialRoomPrefab = null;

    private void Start()
    {
        Debug.Log("RoomGeneration: Start() is running.");

        if (starterRoom == null)
        {
            Debug.LogError("Starter Room is not assigned!");
            return;
        }

        if (roomPrefabs == null || roomPrefabs.Length == 0)
        {
            Debug.LogError("No normal room prefabs assigned!");
            return;
        }

        Debug.Log("Starter room: " + starterRoom.name);
        Debug.Log("Normal prefabs: " + roomPrefabs.Length);
        Debug.Log("Starting room generation...");

        roomList.Add(starterRoom);

        GenerateRooms();
        UpdateLoadedRooms();

        Debug.Log("Room generation finished. Total rooms: " + roomList.Count);
    }

    private bool hasRan = false;
    private void Update()
    {
        CheckRoomTransitions();
    }

    private void GenerateRooms()
    {
        Room previousRoom = starterRoom;

        for (int i = 0; i < totalRooms; i++)
        {
            // The starter room counts as room 1.
            int roomNumber = roomList.Count + 1;

            bool isSpecialRoom =
                roomNumber % specialRoomInterval == 0;

            Room[] selectedPool = roomPrefabs;

            if (isSpecialRoom)
            {
                if (specialRoomPrefabs == null ||
                    specialRoomPrefabs.Length == 0)
                {
                    Debug.LogError(
                        $"Room {roomNumber} should be special, " +
                        "but no special room prefabs are assigned."
                    );

                    return;
                }

                selectedPool = specialRoomPrefabs;
            }

            // Prefab selection can be random.
            // Connector selection is always fixed by the prefab.
            Room prefab;

            if (isSpecialRoom)
            {
                List<Room> availableSpecialRooms = new List<Room>();

                foreach (Room specialRoom in specialRoomPrefabs)
                {
                    if (specialRoom != lastSpecialRoomPrefab)
                    {
                        availableSpecialRooms.Add(specialRoom);
                    }
                }

                prefab = availableSpecialRooms[
                    Random.Range(0, availableSpecialRooms.Count)
                ];

                lastSpecialRoomPrefab = prefab;
            }
            else
            {
                prefab = selectedPool[
                    Random.Range(0, selectedPool.Length)
                ];
            }

            Room newRoom = Instantiate(prefab);

            // Ensure the room's connector references are available.
            // Awake normally runs during Instantiate.
            Transform previousConnector =
                previousRoom.GetExitConnector();

            Transform newConnector =
                newRoom.GetEntryConnector();

            if (previousConnector == null || newConnector == null)
            {
                Debug.LogError(
                    $"Failed to connect room {roomNumber}.",
                    newRoom
                );

                Destroy(newRoom.gameObject);
                return;
            }

            // Rotate the new room so its entry connector faces
            // opposite the previous room's exit connector.
            Quaternion targetRotation = Quaternion.LookRotation(
                -previousConnector.forward,
                previousConnector.up
            );

            Quaternion rotationOffset =
                targetRotation *
                Quaternion.Inverse(newConnector.rotation);

            newRoom.transform.rotation =
                rotationOffset * newRoom.transform.rotation;

            // Align the two connector positions.
            Vector3 positionOffset =
                previousConnector.position -
                newConnector.position;

            newRoom.transform.position += positionOffset;

            // Store the transition between the rooms.
            int previousIndex = roomList.Count - 1;
            int newIndex = roomList.Count;

            roomConnections.Add(new RoomConnection
            {
                connector = previousConnector,
                fromRoomIndex = previousIndex,
                toRoomIndex = newIndex
            });

            roomList.Add(newRoom);

            Debug.Log(
                $"Generated room {roomNumber}: {newRoom.name}" +
                (isSpecialRoom ? " [SPECIAL]" : "")
            );

            previousRoom = newRoom;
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

            float distance = Vector3.Dot(
                player.position - connection.connector.position,
                connection.connector.forward
            );

            if (currentRoomIndex == connection.fromRoomIndex
                && distance > 0.25f)
            {
                currentRoomIndex = connection.toRoomIndex;
                UpdateLoadedRooms();
                return;
            }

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

    public void UpdateRoomindex(int index)
    {
        currentRoomIndex = index;
    }
}
