using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public enum WeaponType
{
    Melee,
    Range
}

public class Weapon : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private float _attackRange;
    [SerializeField] private float _cooldown;

    [SerializeField] private Transform _attackPoint;
    [SerializeField] private LayerMask _enemyLayers;

    [SerializeField] private WeaponType _weaponType;

    private readonly HashSet<Enemy> _hitTargetsThisSwing = new();
    private float _nextAttackTime;
    private Player _player;

    private void Start()
    {
        _player = GetComponentInParent<Player>();
    }

    void Update()
    {
        if (Time.time >= _nextAttackTime && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Attack();
            _nextAttackTime = Time.time + _cooldown;
        }
    }

    private void Attack()
    {
        switch (_weaponType)
        {
            case WeaponType.Melee:
                MeleeAttack();
                break;
            case WeaponType.Range:
                RangeAttack();
                break;
        }
    }

    private void MeleeAttack()
    {
        Vector3 point = _attackPoint ? _attackPoint.position : transform.position;
        Collider[] hits = Physics.OverlapSphere(point, _attackRange, _enemyLayers);

        foreach (Collider hit in hits)
        {
            Enemy target = hit.GetComponent<Enemy>();

            if (target != null && _hitTargetsThisSwing.Add(target))
            {
                _hitTargetsThisSwing.Clear();
                DealDamage(target);
            }
        }
    }

    private void RangeAttack()
    {
        if (!_player.UseArrow())
        {
            Debug.Log("Нет стрел!");
            return;
        }

        Vector3 attackPoint = _attackPoint ? _attackPoint.position : transform.position;
        Vector3 direction = _attackPoint ? _attackPoint.forward : transform.forward;

        if (Physics.Raycast(attackPoint, direction, out RaycastHit hit, _attackRange, _enemyLayers))
        {
            Enemy target = hit.collider.GetComponent<Enemy>();
            if (target != null)
            {
                DealDamage(target);
            }
        }
    }

    private void DealDamage(Enemy target)
    {
        target._health.TakeDamage(_damage, out float _targetHp);

        if (_targetHp == 0)
        {
            Destroy(target.gameObject);
        }
    }
}