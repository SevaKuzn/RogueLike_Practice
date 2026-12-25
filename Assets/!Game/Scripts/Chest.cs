using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Предметы в сундуке")]
    [SerializeField] private GameObject[] itemPrefabs;
    [SerializeField] private int _minItems = 2;
    [SerializeField] private int _maxItems = 4;

    [Header("Настройки спавна")]
    [SerializeField] private float _spawnRadius = 1.5f; // Радиус вокруг сундука для спавна предметов
    [SerializeField] private float _spawnHeight = 0.5f; // Высота, на которой спавнятся предметы

    [Header("Автоматическое открытие")]
    [SerializeField] private float _activationDistance = 2f;

    private bool _isOpen = false;
    private Transform _playerTransform;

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
        if (!_isOpen && _playerTransform != null)
        {
            float distance = Vector3.Distance(transform.position, _playerTransform.position);
            if (distance <= _activationDistance)
            {
                OpenChest();
            }
        }
    }

    private void OpenChest()
    {
        if (_isOpen) return;

        _isOpen = true;
        Debug.Log("Сундук открыт автоматически!");
        SpawnItems();
    }

    private void SpawnItems()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0)
        {
            Debug.LogWarning("В сундуке нет предметов!");
            return;
        }

        int itemCount = Random.Range(_minItems, _maxItems + 1);

        for (int i = 0; i < itemCount; i++)
        {
            GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];

            // Генерируем случайную позицию вокруг сундука
            Vector2 randomCircle = Random.insideUnitCircle * _spawnRadius;
            Vector3 spawnPos = transform.position + new Vector3(randomCircle.x, _spawnHeight, randomCircle.y);

            // Создаем предмет без физики
            GameObject item = Instantiate(prefab, spawnPos, Quaternion.identity);

            Debug.Log($"Из сундука выпал: {item.name}");
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Зона активации
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, _activationDistance);

        // Зона спавна предметов
        Gizmos.color = new Color(0f, 1f, 0f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, _spawnRadius);
    }
}