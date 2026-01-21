using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] int _maxHealth = 100;
    [SerializeField] float _invincibilityDuration = 0.5f;

    int _currentHealth;
    float _lastDamageTime = -999f;
    bool _initialized;

    public int Current => _currentHealth;
    public int Max => _maxHealth;
    public bool IsAlive => _currentHealth > 0;
    public float InvincibilityDuration => _invincibilityDuration;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    void Awake()
    {
        if (!_initialized)
            Initialize(_maxHealth, _invincibilityDuration);
    }

    public void Initialize(int maxHealth, float invincibilityDuration)
    {
        _maxHealth = Mathf.Max(1, maxHealth);
        _invincibilityDuration = Mathf.Max(0f, invincibilityDuration);
        _currentHealth = _maxHealth;
        _initialized = true;
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return;

        if (Time.time - _lastDamageTime < _invincibilityDuration)
            return;

        _lastDamageTime = Time.time;
        _currentHealth = Mathf.Clamp(_currentHealth - amount, 0, _maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_currentHealth == 0)
            OnDied?.Invoke();
    }

    public void Restore(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return;

        _currentHealth = Mathf.Clamp(_currentHealth + amount, 0, _maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }
}
