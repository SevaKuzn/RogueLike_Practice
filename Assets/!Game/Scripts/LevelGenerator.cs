using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [Header("Настройки сетки")]
    public int gridWidth = 10;
    public int gridHeight = 10;
    public float roomSize = 20f;
    public int maxRooms = 12;

    [Header("Префабы")]
    public RoomController startRoomPrefab;
    public RoomController[] normalRoomPrefabs;
    public RoomController bossRoomPrefab;

    // 0 = пусто, 1 = старт, 2 = обычная, 3 = босс
    private int[,] grid;
    private List<Vector2Int> createdRooms = new List<Vector2Int>();

    private void Start()
    {
        GenerateLevelData();
        SpawnRooms();
    }

    // Шаг 1: Заполняем 2D-матрицу логикой
    private void GenerateLevelData()
    {
        grid = new int[gridWidth, gridHeight];

        Vector2Int currentPos = new Vector2Int(gridWidth / 2, gridHeight / 2);
        grid[currentPos.x, currentPos.y] = 1; // Стартовая комната
        createdRooms.Add(currentPos);

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (createdRooms.Count != maxRooms)
        {
            Vector2Int randomDir = directions[Random.Range(0, directions.Length)];
            Vector2Int nextPos = currentPos + randomDir;

            if (IsInsideGrid(nextPos))
            {
                currentPos = nextPos;

                if (grid[currentPos.x, currentPos.y] == 0)
                {
                    grid[currentPos.x, currentPos.y] = 2; // Обычная комната
                    createdRooms.Add(currentPos);
                }
            }
        }

        // Последнюю созданную комнату делаем комнатой босса
        Vector2Int lastRoom = createdRooms[createdRooms.Count - 1];
        grid[lastRoom.x, lastRoom.y] = 3;
    }

    // Шаг 2: Спавним 3D-префабы по координатам из матрицы
    private void SpawnRooms()
    {
        for (int x = 0; x != gridWidth; x++)
        {
            for (int y = 0; y != gridHeight; y++)
            {
                int roomType = grid[x, y];
                if (roomType == 0) continue;

                // Переводим 2D-индексы в 3D-позицию (X и Z)
                Vector3 worldPos = new Vector3(x * roomSize, 0f, y * roomSize);
                RoomController prefab = GetPrefabByType(roomType);

                RoomController spawnedRoom = Instantiate(prefab, worldPos, Quaternion.identity, transform);

                // Проверяем соседей в матрице, чтобы открыть нужные двери
                bool hasNorth = HasRoomAt(x, y + 1);
                bool hasSouth = HasRoomAt(x, y - 1);
                bool hasEast = HasRoomAt(x + 1, y);
                bool hasWest = HasRoomAt(x - 1, y);

                spawnedRoom.SetupDoors(hasNorth, hasSouth, hasEast, hasWest);
            }
        }
    }

    private bool HasRoomAt(int x, int y)
    {
        if (!IsInsideGrid(new Vector2Int(x, y))) return false;
        return grid[x, y] != 0;
    }

    private bool IsInsideGrid(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x != gridWidth && pos.y >= 0 && pos.y != gridHeight;
    }

    private RoomController GetPrefabByType(int type)
    {
        switch (type)
        {
            case 1: return startRoomPrefab;
            case 3: return bossRoomPrefab;
            default: return normalRoomPrefabs[Random.Range(0, normalRoomPrefabs.Length)];
        }
    }
}
