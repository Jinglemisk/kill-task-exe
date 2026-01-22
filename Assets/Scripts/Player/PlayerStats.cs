using System;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerStats : MonoBehaviour
{
    [Header("Vitals")]
    [SerializeField] int _maxWill = 100;
    [SerializeField] int _maxSanity = 100;

    [Header("Ammo")]
    [SerializeField] int _maxAmmo = 60;

    Health _health;
    int _will;
    int _sanity;
    int _ammo;

    public int Health => _health != null ? _health.Current : 0;
    public int MaxHealth => _health != null ? _health.Max : 0;
    public int Will => _will;
    public int MaxWill => _maxWill;
    public int Sanity => _sanity;
    public int MaxSanity => _maxSanity;
    public int Ammo => _ammo;
    public int MaxAmmo => _maxAmmo;
    public bool IsAlive => _health != null && _health.IsAlive;

    public event Action<int, int> OnHealthChanged;
    public event Action<int, int> OnWillChanged;
    public event Action<int, int> OnSanityChanged;
    public event Action<int, int> OnAmmoChanged;
    public event Action OnDied;

    void Awake()
    {
        _health = GetComponent<Health>();
        if (_health != null)
        {
            _health.OnHealthChanged += HandleHealthChanged;
            _health.OnDied += HandleDied;
            HandleHealthChanged(_health.Current, _health.Max);
        }

        _will = _maxWill;
        _sanity = _maxSanity;
        _ammo = _maxAmmo;
    }

    void OnDestroy()
    {
        if (_health == null)
            return;

        _health.OnHealthChanged -= HandleHealthChanged;
        _health.OnDied -= HandleDied;
    }

    public void TakeDamage(int amount)
    {
        if (_health == null)
            return;

        _health.TakeDamage(amount);
    }

    public void RestoreHealth(int amount)
    {
        if (_health == null)
            return;

        _health.Restore(amount);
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

    void HandleHealthChanged(int current, int max)
    {
        OnHealthChanged?.Invoke(current, max);
    }

    void HandleDied()
    {
        Debug.Log("Player died (Health reached 0).");
        OnDied?.Invoke();
    }
}
