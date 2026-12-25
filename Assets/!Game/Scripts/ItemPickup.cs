using UnityEngine;

public abstract class ItemPickup : MonoBehaviour
{
    [SerializeField] protected float _despawnTime = 30f;

    private float _spawnTime;

    protected virtual void Awake()
    {
        _spawnTime = Time.time;
    }

    protected virtual void Update()
    {
        // Уничтожаем предмет через определенное время
        if (Time.time - _spawnTime > _despawnTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                ApplyEffect(player);
                Destroy(gameObject);
            }
        }
    }

    protected abstract void ApplyEffect(Player player);
}