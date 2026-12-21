using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[Serializable] public enum WeaponType
{ 
    Melee, 
    Range 
};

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
        Vector3 point = _attackPoint ? _attackPoint.position : transform.position;
        Collider[] hits = Physics.OverlapSphere(point, _attackRange, _enemyLayers);

        foreach (Collider hit in hits)
        {
            Enemy target = hit.GetComponent<Enemy>();

            if (target != null && _hitTargetsThisSwing.Add(target))
            {
                target._health.TakeDamage(_damage, out float _targetHP);
                if (_targetHP == 0)
                {
                    Destroy(target, 1f);
                }
            }
        }
    }
}
