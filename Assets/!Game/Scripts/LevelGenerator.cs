using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject roomPrefab;
    [SerializeField] private GameObject startRoomPrefab;
    [SerializeField] private GameObject enemyRoomPrefab;
    [SerializeField] private float roomSize = 10f;
    [SerializeField] private int totalRooms = 20;
    [SerializeField] private int enemyRoomCount = 3;
    [SerializeField] private float enemyRoomChance = 0.3f;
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
        StartCoroutine(GenerateLevelCoroutine());
    }

    IEnumerator GenerateLevelCoroutine()
    {
        gridMatrix.Clear();
        placedRoomsCoords.Clear();

        Vector2Int startCoord = Vector2Int.zero;
        PlaceRoom(startCoord, RoomType.Start);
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
                PlaceRoom(newRoomCoord, RoomType.Normal);
                placedRoomsCoords.Add(newRoomCoord);
            }
        }
        ConvertRoomsToEnemyRooms();

        yield return new WaitForEndOfFrame();

        ConfigureDoors();
        if (!GameObject.Find("Player"))
        {
            SpawnPlayer();
        }
    }

    private enum RoomType { Start, Normal, Enemy }

    void PlaceRoom(Vector2Int gridCoord, RoomType type)
    {
        float worldX = gridCoord.x * roomSize;
        float worldZ = gridCoord.y * roomSize;
        Vector3 worldPosition = new Vector3(worldX, 0f, worldZ);

        GameObject prefabToSpawn;
        switch (type)
        {
            case RoomType.Start:
                prefabToSpawn = startRoomPrefab;
                break;
            case RoomType.Enemy:
                prefabToSpawn = enemyRoomPrefab;
                break;
            default:
                prefabToSpawn = roomPrefab;
                break;
        }

        GameObject newRoom = Instantiate(prefabToSpawn, worldPosition, Quaternion.identity);
        newRoom.name = $"{type}_{gridCoord.x}_{gridCoord.y}";

        if (parentTransform != null)
            newRoom.transform.SetParent(parentTransform);

        gridMatrix.Add(gridCoord, newRoom);
    }
    private void ConvertRoomsToEnemyRooms()
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        foreach (var coord in placedRoomsCoords)
        {
            if (coord != Vector2Int.zero)
                candidates.Add(coord);
        }

        for (int i = 0; i < candidates.Count; i++)
        {
            int randomIndex = Random.Range(i, candidates.Count);
            Vector2Int temp = candidates[i];
            candidates[i] = candidates[randomIndex];
            candidates[randomIndex] = temp;
        }

        int count = enemyRoomCount > 0
            ? enemyRoomCount
            : Mathf.FloorToInt(candidates.Count * enemyRoomChance);

        count = Mathf.Min(count, candidates.Count);

        for (int i = 0; i < count; i++)
        {
            Vector2Int coord = candidates[i];

            GameObject oldRoom = gridMatrix[coord];
            Destroy(oldRoom);
            gridMatrix.Remove(coord);

            PlaceRoom(coord, RoomType.Enemy);
        }
    }

    void ConfigureDoors()
    {
        foreach (var kvp in gridMatrix)
        {
            Vector2Int coord = kvp.Key;
            GameObject roomObj = kvp.Value;

            Room roomScript = roomObj.GetComponent<Room>();
            if (roomScript == null) continue;

            bool hasNorth = gridMatrix.ContainsKey(coord + new Vector2Int(0, 1));
            bool hasSouth = gridMatrix.ContainsKey(coord + new Vector2Int(0, -1));
            bool hasEast = gridMatrix.ContainsKey(coord + new Vector2Int(1, 0));
            bool hasWest = gridMatrix.ContainsKey(coord + new Vector2Int(-1, 0));

            bool showNorth = true;
            bool showSouth = !hasSouth;
            bool showEast = true;
            bool showWest = !hasWest;

            roomScript.SetDoorsActive(showNorth, showSouth, showEast, showWest);
        }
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

        Instantiate(playerPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
    }
}