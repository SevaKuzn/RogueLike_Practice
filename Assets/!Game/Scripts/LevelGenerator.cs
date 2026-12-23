using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject roomPrefab;
    [SerializeField] private GameObject startRoomPrefab;
    [SerializeField] private float roomSize = 10f;
    [SerializeField] private int totalRooms = 20;

    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private SpawnMode spawnMode = SpawnMode.RandomRoom;

    private enum SpawnMode
    {
        StartRoom,
        RandomRoom,
        LastRoom
    }

    [SerializeField] private Transform parentTransform;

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

        PlaceRoom(startCoord, isStartRoom: true);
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
                PlaceRoom(newRoomCoord, isStartRoom: false);
                placedRoomsCoords.Add(newRoomCoord);
            }
        }
        SpawnPlayer();
    }

    void PlaceRoom(Vector2Int gridCoord, bool isStartRoom)
    {
        float worldX = gridCoord.x * roomSize;
        float worldZ = gridCoord.y * roomSize;
        Vector3 worldPosition = new Vector3(worldX, 0f, worldZ);

        GameObject prefabToSpawn;
        if (isStartRoom)
        {
            prefabToSpawn = startRoomPrefab;
        }
        else
        {
            prefabToSpawn = roomPrefab;
        }

        GameObject newRoom = Instantiate(prefabToSpawn, worldPosition, Quaternion.identity);
        newRoom.name = isStartRoom
            ? $"StartRoom_{gridCoord.x}_{gridCoord.y}"
            : $"Room_{gridCoord.x}_{gridCoord.y}";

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