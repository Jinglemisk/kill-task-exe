using UnityEngine;

[RequireComponent(typeof(Health))]
public class TargetDummy : MonoBehaviour, IDamageable
{
    [SerializeField] bool _destroyOnDeath;
    [SerializeField] bool _debugHits;

    Health _health;

    void Awake()
    {
        _health = GetComponent<Health>();
        if (_health != null)
        {
            _health.OnHealthChanged += HandleHealthChanged;
            _health.OnDied += HandleDied;
            HandleHealthChanged(_health.Current, _health.Max);
        }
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

    void HandleHealthChanged(int current, int max)
    {
        if (_debugHits)
            Debug.Log($"{name} took damage. Health: {current}/{max}");
    }

    void HandleDied()
    {
        if (_destroyOnDeath)
            Destroy(gameObject);
    }
}
