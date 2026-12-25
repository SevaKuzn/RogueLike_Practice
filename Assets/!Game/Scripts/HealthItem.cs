using UnityEngine;

public class HealthItem : ItemPickup
{
    [SerializeField] private float _healAmount = 10f;

    protected override void ApplyEffect(Player player)
    {
        player.AddHealth(_healAmount);
    }
}