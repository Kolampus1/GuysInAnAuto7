using TMPro;
using UnityEngine;

public class HealthCounter : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private TextMeshProUGUI _healthText;

    private void OnEnable()
    {
        _health.Changed += UpdateText;
    }

    private void Start()
    {
        UpdateText(_health.CurrentHealth);
    }

    private void OnDisable()
    {
        _health.Changed -= UpdateText;
    }

    private void UpdateText(int health)
    {
        _healthText.text = health.ToString();
    }
}
