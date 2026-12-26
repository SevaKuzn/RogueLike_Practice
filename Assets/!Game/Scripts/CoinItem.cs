using UnityEngine;

public class CoinItem : ItemPickup
{
    [SerializeField] private int _coinValue = 1;

    protected override void ApplyEffect(Player player)
    {
        CurrencyManager.Instance.AddCoins(_coinValue);
    }
}