using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 5;

    private int _currentHealth;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsAlive => _currentHealth > 0;

    public event Action Damaged;
    public event Action Died;
    public event Action<int> Changed;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsAlive == false)
            return;

        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Changed?.Invoke(_currentHealth);
            Died?.Invoke();
            return;
        }

        Changed?.Invoke(_currentHealth);
        Damaged?.Invoke();
    }

    public bool Heal(int amount)
    {
        if (amount <= 0 || IsAlive == false)
            return false;

        if (_currentHealth < _maxHealth)
        {
            _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
            Changed?.Invoke(_currentHealth);
        }

        return true;
    }
}
