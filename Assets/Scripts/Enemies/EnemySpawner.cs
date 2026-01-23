using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] GameObject _enemyPrefab;

    [Header("Timing")]
    [SerializeField] float _initialSpawnDelay = 1f;
    [FormerlySerializedAs("_respawnDelay")]
    [SerializeField] float _spawnInterval = 3f;
    [SerializeField] int _maxAlive = 5;

    [Header("Arena Bounds")]
    [SerializeField] string _arenaFloorName = "ArenaFloor";
    [SerializeField] float _spawnRadiusMultiplier = 0.75f;
    [SerializeField] float _minDistanceFromPlayer = 10f;
    [SerializeField] int _maxSpawnAttempts = 20;
    [SerializeField] float _navMeshSampleRadius = 2f;
    [SerializeField] float _spawnHeightOffset = 0f;

    Transform _arenaFloor;
    Renderer _arenaRenderer;
    Collider _arenaCollider;
    Transform _player;
    readonly HashSet<Enemy> _activeEnemies = new HashSet<Enemy>();
    Coroutine _spawnRoutine;

    void Start()
    {
        FindArenaFloor();
        FindPlayer();

        if (_enemyPrefab == null)
        {
            Debug.LogWarning("EnemySpawner: Enemy prefab is not assigned.");
            return;
        }

        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        if (_initialSpawnDelay > 0f)
            yield return new WaitForSeconds(_initialSpawnDelay);

        while (isActiveAndEnabled)
        {
            if (_maxAlive <= 0 || _activeEnemies.Count < _maxAlive)
                SpawnEnemy();

            if (_spawnInterval > 0f)
                yield return new WaitForSeconds(_spawnInterval);
            else
                yield return null;
        }
    }

    void SpawnEnemy()
    {
        if (_enemyPrefab == null)
            return;

        Vector3 spawnPos;
        if (!TryGetSpawnPoint(out spawnPos))
            spawnPos = transform.position;

        if (_spawnHeightOffset != 0f)
            spawnPos.y += _spawnHeightOffset;

        Quaternion rotation = Quaternion.identity;
        if (_player != null)
        {
            Vector3 toPlayer = _player.position - spawnPos;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.01f)
                rotation = Quaternion.LookRotation(toPlayer);
        }

        GameObject instance = Instantiate(_enemyPrefab, spawnPos, rotation);
        Enemy enemy = instance.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogWarning("EnemySpawner: Spawned prefab has no Enemy component.");
            return;
        }

        if (_activeEnemies.Add(enemy))
            enemy.OnDied += HandleEnemyDied;
    }

    void HandleEnemyDied(Enemy enemy)
    {
        if (enemy == null)
            return;

        enemy.OnDied -= HandleEnemyDied;
        _activeEnemies.Remove(enemy);
    }

    bool TryGetSpawnPoint(out Vector3 position)
    {
        position = transform.position;

        if (_arenaRenderer == null && _arenaCollider == null)
            return false;

        Bounds bounds = _arenaRenderer != null ? _arenaRenderer.bounds : _arenaCollider.bounds;
        Vector3 center = bounds.center;
        float radius = Mathf.Min(bounds.extents.x, bounds.extents.z) * _spawnRadiusMultiplier;

        if (radius <= 0.1f)
            return false;

        for (int i = 0; i < _maxSpawnAttempts; i++)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            Vector3 candidate = new Vector3(center.x + offset.x, center.y + 2f, center.z + offset.y);

            if (_player != null)
            {
                Vector3 playerFlat = new Vector3(_player.position.x, candidate.y, _player.position.z);
                if (Vector3.Distance(candidate, playerFlat) < _minDistanceFromPlayer)
                    continue;
            }

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, _navMeshSampleRadius, NavMesh.AllAreas))
            {
                position = hit.position;
                return true;
            }
        }

        return false;
    }

    void FindArenaFloor()
    {
        GameObject floor = GameObject.Find(_arenaFloorName);
        if (floor == null)
        {
            Debug.LogWarning($"EnemySpawner: Could not find arena floor named '{_arenaFloorName}'.");
            return;
        }

        _arenaFloor = floor.transform;
        _arenaRenderer = floor.GetComponent<Renderer>();
        _arenaCollider = floor.GetComponent<Collider>();
    }

    void FindPlayer()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            _player = player.transform;
            return;
        }

        PlayerStats stats = FindObjectOfType<PlayerStats>();
        if (stats != null)
            _player = stats.transform;
    }

    void OnDisable()
    {
        if (_spawnRoutine == null)
            return;

        StopCoroutine(_spawnRoutine);
        _spawnRoutine = null;
    }
}
