using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

public class Health
{
    private readonly float _minHealth;
    private readonly float _maxHealth;

    private float _currentHealth;
    public Health(float minHealth, float maxHealth)
    {
        _minHealth = minHealth;
        _maxHealth = maxHealth;

        _currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, out float targetHp)
    {
        targetHp = _currentHealth;
        if (_currentHealth <= damage)
        {
            _currentHealth = 0f;
            targetHp = 0f;
        }
        else
        {
            _currentHealth -= damage;
        }
        Debug.Log($"Текущее здоровье {_currentHealth}");
    }

    public void HealHealth(float heal)
    {
        if (_currentHealth == 0)
        {
            return;
        }
        if ((_currentHealth + heal) >= _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
        else
        {
            _currentHealth += heal;
        }
    }
}
