using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [Header("Характеристики")]
    [SerializeField] private float _maxHealth = 50f;
    [SerializeField] private float _damage = 10f;

    [Header("Настройки ИИ")]
    [SerializeField] private float _moveSpeed = 3.5f;
    [SerializeField] private float _attackRange = 1.5f;
    [SerializeField] private float _attackCooldown = 1.5f;

    public Health _health;

    private NavMeshAgent _agent;
    private Transform _playerTransform;
    private float _lastAttackTime;
    private bool _isDead;
    private Player _player;
    private void Start()
    {
        _health = new Health(0, _maxHealth);

        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = _moveSpeed;
        _agent.stoppingDistance = _attackRange;

        TryFindPlayer();
    }

    private void Update()
    {
        if (_playerTransform == null)
        {
            TryFindPlayer();
            return;
        }
        _agent.SetDestination(_playerTransform.position);

        float distanceToPlayer = Vector3.Distance(transform.position, _playerTransform.position);

        if (distanceToPlayer <= _attackRange)
        {
            TryAttack();
        }
    }

    private void TryFindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        _player = playerObj.GetComponent<Player>();
        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
        }
    }

    private void TryAttack()
    {
        if (Time.time - _lastAttackTime >= _attackCooldown)
        {
            _lastAttackTime = Time.time;
            _player._health.TakeDamage(_damage, out float currentHP);
            if (currentHP == 0)
            {
                Destroy(_player);
            }
        }
    }
}