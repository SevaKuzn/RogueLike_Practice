using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _damage;

    public Health _health;

    private void Start()
    {
        _health = new Health(0, _maxHealth);
    }
}
