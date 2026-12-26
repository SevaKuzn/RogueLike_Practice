using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoinUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _coinText;

    private void Update()
    {
        _coinText.text = $"Coins: {CurrencyManager.Instance.Coins}";
    }
}