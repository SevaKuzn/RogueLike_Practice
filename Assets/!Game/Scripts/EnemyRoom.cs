using System.Collections.Generic;
using UnityEngine;

public class EnemyRoom : MonoBehaviour
{
    [Header("Враги")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Активация боя")]
    [SerializeField] private Collider battleTrigger;
    [SerializeField] private float activationDistance = 5f;

    [Header("Награда за победу")]
    [SerializeField] private GameObject chestPrefab; // Префаб сундука
    [SerializeField] private float chestSpawnHeight = 0.5f; // Высота, на которой появится сундук

    private Room _room;
    private List<GameObject> _activeEnemies = new List<GameObject>();
    private bool _battleStarted = false;
    private bool _battleWon = false;
    private bool _chestSpawned = false;
    private Transform _playerTransform;

    private void Awake()
    {
        _room = GetComponent<Room>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        // Альтернативная активация по расстоянию
        if (!_battleStarted && _playerTransform != null)
        {
            float distance = Vector3.Distance(transform.position, _playerTransform.position);
            if (distance < activationDistance)
            {
                StartBattle();
            }
        }

        if (!_battleStarted || _battleWon) return;

        _activeEnemies.RemoveAll(e => e == null);

        // Все враги побеждены!
        if (_activeEnemies.Count == 0)
        {
            _battleWon = true;
            Debug.Log($"[{gameObject.name}] Все враги побеждены! Разблокируем двери и спавним сундук.");

            UnlockAllDoorsOnLevel();
            SpawnChest();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !_battleStarted)
        {
            StartBattle();
        }
    }

    private void StartBattle()
    {
        if (_battleStarted) return;

        _battleStarted = true;
        Debug.Log($"[{gameObject.name}] === БОЙ НАЧАЛСЯ! ===");

        LockAllDoorsOnLevel();
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            GameObject enemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            enemy.transform.SetParent(transform);
            _activeEnemies.Add(enemy);
        }
        Debug.Log($"[{gameObject.name}] Заспавнено врагов: {_activeEnemies.Count}");
    }

    // НОВЫЙ МЕТОД: спавн сундука в центре комнаты после победы
    private void SpawnChest()
    {
        if (_chestSpawned) return;

        if (chestPrefab == null)
        {
            Debug.LogWarning($"[{gameObject.name}] chestPrefab не назначен! Сундук не будет создан.");
            return;
        }

        _chestSpawned = true;

        // Спавним сундук в центре комнаты с небольшим смещением по высоте,
        // чтобы он не оказался внутри пола
        Vector3 spawnPos = transform.position + Vector3.up * chestSpawnHeight;

        GameObject chest = Instantiate(chestPrefab, spawnPos, Quaternion.identity);
        chest.name = $"Chest_{gameObject.name}";

        Debug.Log($"[{gameObject.name}] Сундук с лутом появился в центре комнаты!");
    }

    // Блокирует двери ВСЕХ комнат на уровне
    private void LockAllDoorsOnLevel()
    {
        Room[] allRooms = FindObjectsByType<Room>();
        foreach (Room room in allRooms)
        {
            room.LockAllDoors();
        }
    }

    // Разблокирует двери ВСЕХ комнат на уровне
    private void UnlockAllDoorsOnLevel()
    {
        Room[] allRooms = FindObjectsByType<Room>();
        foreach (Room room in allRooms)
        {
            room.UnlockAllDoors();
        }
    }
}