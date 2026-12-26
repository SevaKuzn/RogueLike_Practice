using System.Collections.Generic;
using UnityEngine;

public class EnemyRoom : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Collider battleTrigger;
    [SerializeField] private float activationDistance = 5f;
    [SerializeField] private GameObject chestPrefab;
    [SerializeField] private float chestSpawnHeight = 0.5f;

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

        if (_activeEnemies.Count == 0)
        {
            _battleWon = true;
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
    }

    private void SpawnChest()
    {
        if (_chestSpawned) return;

        if (chestPrefab == null)
        {
            return;
        }

        _chestSpawned = true;
        Vector3 spawnPos = transform.position + Vector3.up * chestSpawnHeight;

        GameObject chest = Instantiate(chestPrefab, spawnPos, Quaternion.identity);
        chest.name = $"Chest_{gameObject.name}";
    }

    private void LockAllDoorsOnLevel()
    {
        Room[] allRooms = FindObjectsByType<Room>();
        foreach (Room room in allRooms)
        {
            room.LockAllDoors();
        }
    }

    private void UnlockAllDoorsOnLevel()
    {
        Room[] allRooms = FindObjectsByType<Room>();
        foreach (Room room in allRooms)
        {
            room.UnlockAllDoors();
        }
    }
}