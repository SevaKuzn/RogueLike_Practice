using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private GameObject[] itemPrefabs;
    [SerializeField] private int _minItems = 2;
    [SerializeField] private int _maxItems = 4;
    [SerializeField] private float _spawnRadius = 1.5f;
    [SerializeField] private float _spawnHeight = 0.5f;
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
        SpawnItems();
    }

    private void SpawnItems()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0)
        {
            return;
        }

        int itemCount = Random.Range(_minItems, _maxItems + 1);

        for (int i = 0; i < itemCount; i++)
        {
            GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];

            Vector2 randomCircle = Random.insideUnitCircle * _spawnRadius;
            Vector3 spawnPos = transform.position + new Vector3(randomCircle.x, _spawnHeight, randomCircle.y);

            GameObject item = Instantiate(prefab, spawnPos, Quaternion.identity);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, _activationDistance);

        Gizmos.color = new Color(0f, 1f, 0f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, _spawnRadius);
    }
}