using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Enemy))]
public class EnemyEventEmitter : MonoBehaviour
{
    public static event Action<Enemy> OnEnemyDied;

    Enemy _enemy;

    void Awake()
    {
        _enemy = GetComponent<Enemy>();
        if (_enemy == null)
            enabled = false;
    }

    void OnEnable()
    {
        if (_enemy != null)
            _enemy.OnDied += HandleDied;
    }

    void OnDisable()
    {
        if (_enemy != null)
            _enemy.OnDied -= HandleDied;
    }

    void HandleDied(Enemy enemy)
    {
        OnEnemyDied?.Invoke(enemy);
    }
}
