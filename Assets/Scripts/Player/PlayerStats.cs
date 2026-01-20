using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Vitals")]
    [SerializeField] int _maxHealth = 100;
    [SerializeField] int _maxWill = 100;
    [SerializeField] int _maxSanity = 100;

    [Header("Ammo")]
    [SerializeField] int _maxAmmo = 60;

    [Header("Damage")]
    [SerializeField] float _invincibilityDuration = 0.5f;

    int _health;
    int _will;
    int _sanity;
    int _ammo;
    float _lastDamageTime = -999f;

    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public int Will => _will;
    public int MaxWill => _maxWill;
    public int Sanity => _sanity;
    public int MaxSanity => _maxSanity;
    public int Ammo => _ammo;
    public int MaxAmmo => _maxAmmo;
    public bool IsAlive => _health > 0;

    public event Action<int, int> OnHealthChanged;
    public event Action<int, int> OnWillChanged;
    public event Action<int, int> OnSanityChanged;
    public event Action<int, int> OnAmmoChanged;
    public event Action OnDied;

    void Awake()
    {
        _health = _maxHealth;
        _will = _maxWill;
        _sanity = _maxSanity;
        _ammo = _maxAmmo;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return;

        if (Time.time - _lastDamageTime < _invincibilityDuration)
            return;

        _lastDamageTime = Time.time;
        _health = Mathf.Clamp(_health - amount, 0, _maxHealth);
        OnHealthChanged?.Invoke(_health, _maxHealth);

        if (_health == 0)
            OnDied?.Invoke();
    }

    public void RestoreHealth(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return;

        _health = Mathf.Clamp(_health + amount, 0, _maxHealth);
        OnHealthChanged?.Invoke(_health, _maxHealth);
    }

    public void AddWill(int amount)
    {
        if (amount == 0)
            return;

        _will = Mathf.Clamp(_will + amount, 0, _maxWill);
        OnWillChanged?.Invoke(_will, _maxWill);
    }

    public void AddSanity(int amount)
    {
        if (amount == 0)
            return;

        _sanity = Mathf.Clamp(_sanity + amount, 0, _maxSanity);
        OnSanityChanged?.Invoke(_sanity, _maxSanity);
    }

    public bool TryConsumeAmmo(int amount = 1)
    {
        if (amount <= 0)
            return true;

        if (_ammo < amount)
            return false;

        _ammo -= amount;
        OnAmmoChanged?.Invoke(_ammo, _maxAmmo);
        return true;
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0)
            return;

        _ammo = Mathf.Clamp(_ammo + amount, 0, _maxAmmo);
        OnAmmoChanged?.Invoke(_ammo, _maxAmmo);
    }
}
