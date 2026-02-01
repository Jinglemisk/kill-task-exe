using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public class EnemySpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject _enemyPrefab;
    [SerializeField] GameObject _largeEnemyPrefab;
    [SerializeField, Range(0f, 1f)] float _largeEnemyChance = 0.3f;

    [Header("Timing")]
    [SerializeField] float _initialSpawnDelay = 1f;
    [Tooltip("How many enemies to spawn per tick while under the max-alive cap.")]
    [SerializeField] int _spawnBurstSize = 1;
    [SerializeField] float _minSpawnInterval = 0.35f;
    [SerializeField] float _fallbackSpawnInterval = 3f;
    [SerializeField] int _fallbackMaxAlive = 0;
    [SerializeField] AnimationCurve _spawnIntervalByKills = new AnimationCurve(
        new Keyframe(0f, 3f),
        new Keyframe(10f, 2f),
        new Keyframe(25f, 1.2f),
        new Keyframe(40f, 0.8f)
    );
    [SerializeField] AnimationCurve _maxAliveByKills = new AnimationCurve(
        new Keyframe(0f, 2f),
        new Keyframe(5f, 2f),
        new Keyframe(15f, 5f),
        new Keyframe(30f, 8f)
    );

    [Header("Arena Bounds")]
    [SerializeField] string _arenaFloorName = "ArenaFloor";
    [SerializeField] float _spawnRadiusMultiplier = 0.75f;
    [SerializeField] float _minDistanceFromPlayer = 5f;
    [SerializeField] int _maxSpawnAttempts = 3;
    [SerializeField] float _navMeshSampleRadius = 2f;
    [SerializeField] float _spawnHeightOffset = 0f;

    [Header("Visibility")]
    [SerializeField] VisibilityChecker _visibilityChecker;
    [SerializeField] LayerMask _visibilityBlockerMask;
    [SerializeField] float _visibilityCheckHeight = 1.2f;

    Transform _arenaFloor;
    Renderer _arenaRenderer;
    Collider _arenaCollider;
    Transform _player;
    Camera _mainCamera;
    GameManager _gameManager;
    readonly HashSet<Enemy> _activeEnemies = new HashSet<Enemy>();
    Coroutine _spawnRoutine;
    int _kills;

    public event Action<GameObject> OnEnemySpawned;
    public event Action<int> OnAliveCountChanged;

    void Start()
    {
        FindArenaFloor();
        FindPlayer();
        _mainCamera = Camera.main;
        if (_visibilityChecker == null && _mainCamera != null)
            _visibilityChecker = _mainCamera.GetComponent<VisibilityChecker>();
        if (_visibilityChecker == null)
            _visibilityChecker = FindObjectOfType<VisibilityChecker>();
        _gameManager = GameManager.Instance != null ? GameManager.Instance : FindObjectOfType<GameManager>();
        if (_gameManager != null)
            _gameManager.OnGameOver += HandleGameOver;

        if (_enemyPrefab == null && _largeEnemyPrefab == null)
        {
            Debug.LogWarning("EnemySpawner: Enemy prefabs are not assigned.");
            return;
        }

        OnAliveCountChanged?.Invoke(_activeEnemies.Count);
        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        if (_initialSpawnDelay > 0f)
            yield return new WaitForSeconds(_initialSpawnDelay);

        while (isActiveAndEnabled)
        {
            int maxAlive = EvaluateMaxAlive();
            if (maxAlive > 0)
            {
                int deficit = maxAlive - _activeEnemies.Count;
                int spawnCount = Mathf.Min(_spawnBurstSize, deficit);
                for (int i = 0; i < spawnCount; i++)
                    SpawnEnemy();
            }

            float interval = EvaluateSpawnInterval();
            if (interval > 0f)
                yield return new WaitForSeconds(interval);
            else
                yield return null;
        }
    }

    void SpawnEnemy()
    {
        GameObject prefab = ChoosePrefab();
        if (prefab == null)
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

        GameObject instance = Instantiate(prefab, spawnPos, rotation);
        Enemy enemy = instance.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogWarning("EnemySpawner: Spawned prefab has no Enemy component.");
            return;
        }

        if (_activeEnemies.Add(enemy))
        {
            enemy.OnDied += HandleEnemyDied;
            OnAliveCountChanged?.Invoke(_activeEnemies.Count);
        }

        OnEnemySpawned?.Invoke(instance);
    }

    void HandleEnemyDied(Enemy enemy)
    {
        if (enemy == null)
            return;

        enemy.OnDied -= HandleEnemyDied;

        if (_activeEnemies.Remove(enemy))
        {
            _kills = Mathf.Max(0, _kills + 1);
            OnAliveCountChanged?.Invoke(_activeEnemies.Count);
        }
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
            Vector2 offset = UnityEngine.Random.insideUnitCircle * radius;
            Vector3 candidate = new Vector3(center.x + offset.x, center.y + 2f, center.z + offset.y);

            if (_player != null)
            {
                Vector3 playerFlat = new Vector3(_player.position.x, candidate.y, _player.position.z);
                if (Vector3.Distance(candidate, playerFlat) < _minDistanceFromPlayer)
                    continue;
            }

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, _navMeshSampleRadius, NavMesh.AllAreas))
            {
                if (IsHiddenFromCamera(hit.position))
                {
                    position = hit.position;
                    return true;
                }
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

    GameObject ChoosePrefab()
    {
        if (_enemyPrefab == null)
            return _largeEnemyPrefab;

        if (_largeEnemyPrefab == null)
            return _enemyPrefab;

        return UnityEngine.Random.value < _largeEnemyChance ? _largeEnemyPrefab : _enemyPrefab;
    }

    bool IsHiddenFromCamera(Vector3 position)
    {
        if (_visibilityChecker != null)
            return _visibilityChecker.IsPointHidden(position, _visibilityBlockerMask, _visibilityCheckHeight);

        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
            if (_mainCamera == null)
                return true;
        }

        Vector3 checkPoint = position + Vector3.up * _visibilityCheckHeight;
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(_mainCamera);
        Bounds bounds = new Bounds(checkPoint, Vector3.one * 0.2f);

        bool inFrustum = GeometryUtility.TestPlanesAABB(planes, bounds);
        if (!inFrustum)
            return true;

        Vector3 origin = _mainCamera.transform.position;
        Vector3 toPoint = checkPoint - origin;
        float distance = toPoint.magnitude;
        if (distance <= 0.01f)
            return false;

        if (Physics.Raycast(origin, toPoint.normalized, out RaycastHit hit, distance, _visibilityBlockerMask, QueryTriggerInteraction.Ignore))
            return true;

        return false;
    }

    float EvaluateSpawnInterval()
    {
        float interval = _spawnIntervalByKills != null && _spawnIntervalByKills.length > 0
            ? _spawnIntervalByKills.Evaluate(_kills)
            : _fallbackSpawnInterval;

        return Mathf.Max(_minSpawnInterval, interval);
    }

    int EvaluateMaxAlive()
    {
        float value = _maxAliveByKills != null && _maxAliveByKills.length > 0
            ? _maxAliveByKills.Evaluate(_kills)
            : _fallbackMaxAlive;

        return Mathf.Max(0, Mathf.RoundToInt(value));
    }

    void OnDisable()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }

        if (_gameManager != null)
            _gameManager.OnGameOver -= HandleGameOver;
    }

    void HandleGameOver()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
    }

    void OnValidate()
    {
        _spawnBurstSize = Mathf.Max(1, _spawnBurstSize);
        _minSpawnInterval = Mathf.Max(0.05f, _minSpawnInterval);
        _fallbackSpawnInterval = Mathf.Max(0.05f, _fallbackSpawnInterval);
        _fallbackMaxAlive = Mathf.Max(0, _fallbackMaxAlive);
        _spawnRadiusMultiplier = Mathf.Clamp(_spawnRadiusMultiplier, 0.1f, 1f);
        _minDistanceFromPlayer = Mathf.Max(0f, _minDistanceFromPlayer);
        _maxSpawnAttempts = Mathf.Clamp(_maxSpawnAttempts, 1, 50);
        _navMeshSampleRadius = Mathf.Max(0.1f, _navMeshSampleRadius);
        _visibilityCheckHeight = Mathf.Max(0.1f, _visibilityCheckHeight);

        if (_visibilityBlockerMask == 0)
            _visibilityBlockerMask = LayerMask.GetMask("Environment", "Default");
    }
}
