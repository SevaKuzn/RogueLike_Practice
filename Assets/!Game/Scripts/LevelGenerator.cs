using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameObject roomPrefab;
    public float roomSize = 10f;
    public int totalRooms = 20;
    public GameObject playerPrefab;
    public SpawnMode spawnMode = SpawnMode.RandomRoom;

    public enum SpawnMode
    {
        StartRoom,
        RandomRoom,
        LastRoom
    }

    public Transform parentTransform;

    private Dictionary<Vector2Int, GameObject> gridMatrix = new Dictionary<Vector2Int, GameObject>();
    private List<Vector2Int> placedRoomsCoords = new List<Vector2Int>();

    private Vector2Int[] directions = {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1)
    };

    void Start()
    {
        GenerateLevel();
    }

    void GenerateLevel()
    {
        gridMatrix.Clear();
        placedRoomsCoords.Clear();

        Vector2Int startCoord = Vector2Int.zero;
        PlaceRoom(startCoord);
        placedRoomsCoords.Add(startCoord);

        int attempts = 0;
        int maxAttempts = totalRooms * 10;

        while (placedRoomsCoords.Count < totalRooms && attempts < maxAttempts)
        {
            attempts++;
            Vector2Int randomExistingRoom = placedRoomsCoords[Random.Range(0, placedRoomsCoords.Count)];
            Vector2Int randomDirection = directions[Random.Range(0, directions.Length)];
            Vector2Int newRoomCoord = randomExistingRoom + randomDirection;

            if (!gridMatrix.ContainsKey(newRoomCoord))
            {
                PlaceRoom(newRoomCoord);
                placedRoomsCoords.Add(newRoomCoord);
            }
        }
        SpawnPlayer();
    }

    void PlaceRoom(Vector2Int gridCoord)
    {
        float worldX = gridCoord.x * roomSize;
        float worldZ = gridCoord.y * roomSize;
        Vector3 worldPosition = new Vector3(worldX, 0f, worldZ);

        GameObject newRoom = Instantiate(roomPrefab, worldPosition, Quaternion.identity);
        newRoom.name = $"Room_{gridCoord.x}_{gridCoord.y}";

        if (parentTransform != null)
            newRoom.transform.SetParent(parentTransform);

        gridMatrix.Add(gridCoord, newRoom);
    }

    void SpawnPlayer()
    {
        Vector2Int targetRoomCoord;
        switch (spawnMode)
        {
            case SpawnMode.StartRoom:
                targetRoomCoord = placedRoomsCoords[0];
                break;
            case SpawnMode.LastRoom:
                targetRoomCoord = placedRoomsCoords[placedRoomsCoords.Count - 1];
                break;
            case SpawnMode.RandomRoom:
            default:
                targetRoomCoord = placedRoomsCoords[Random.Range(0, placedRoomsCoords.Count)];
                break;
        }

        GameObject targetRoom = gridMatrix[targetRoomCoord];
        RoomSpawnPoint spawnPoint = targetRoom.GetComponentInChildren<RoomSpawnPoint>();

        Vector3 spawnPosition;
        Quaternion spawnRotation;
        spawnPosition = spawnPoint.transform.position;
        spawnRotation = spawnPoint.transform.rotation;

        Instantiate(playerPrefab, spawnPosition, spawnRotation);
    }
}