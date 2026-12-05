using TMPro;
using UnityEngine;

public class MoneyCounter : MonoBehaviour
{
    [SerializeField] private MoneyCollector _moneyCollector;
    [SerializeField] private TextMeshProUGUI _moneyText;

    private void OnEnable()
    {
        _moneyCollector.Changed += UpdateText;
        UpdateText(_moneyCollector.CollectedCount);
    }

    private void OnDisable()
    {
        _moneyCollector.Changed -= UpdateText;
    }

    private void UpdateText(int count)
    {
        _moneyText.text = count.ToString();
    }
}