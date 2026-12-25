using UnityEngine;

public class ArrowItem : ItemPickup
{
    [SerializeField] private int _arrowAmount = 5;

    protected override void ApplyEffect(Player player)
    {
        player.AddArrows(_arrowAmount);
    }
}