using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] int _maxHealth = 40;
    [SerializeField] float _invincibilityDuration = 0f;
    [SerializeField] int _meleeDamage = 10;

    [Header("Perception")]
    [SerializeField] float _aggroRange = 8f;
    [SerializeField] float _attackRange = 1.6f;
    [SerializeField] float _repathInterval = 0.25f;

    [Header("Attack")]
    [SerializeField] float _attackCooldown = 1f;
    [SerializeField] float _attackDamageDelay = 0.1f;
    [SerializeField] float _attackFaceDuration = 0.08f;
    [SerializeField] float _attackRecoverTime = 0.2f;
    [SerializeField] LayerMask _attackMask;
    [SerializeField] Transform _attackOrigin;

    [Header("Death")]
    [SerializeField] float _deathSinkDelay = 10f;
    [SerializeField] float _deathSinkDuration = 1.5f;
    [SerializeField] float _deathSinkDistance = 2f;

    [Header("Hit Reaction")]
    [SerializeField] float _hitStunDuration = 0.25f;
    [SerializeField] bool _debugDamage;

    [Header("Animation")]
    [SerializeField] Animator _animator;
    [SerializeField] string _isMovingParam = "IsMoving";
    [SerializeField] string _moveXParam = "moveX";
    [SerializeField] string _moveYParam = "moveY";
    [SerializeField] string _attackLeftTrigger = "AttackLeft";
    [SerializeField] string _attackRightTrigger = "AttackRight";
    [SerializeField] string _attackFallbackTrigger = "Attack";
    [SerializeField] string _hitTrigger = "Hit";
    [SerializeField] string _dieTrigger = "Die";

    Health _health;
    NavMeshAgent _agent;
    Transform _target;
    float _nextRepathTime;
    float _nextAttackTime;
    bool _isDead;
    bool _isAttacking;
    bool _isHitStunned;
    float _hitStunEndsAt;
    int _lastHealth;
    Coroutine _attackRoutine;

    public event Action<Enemy> OnDied;

    void Awake()
    {
        _health = GetComponent<Health>();
        _agent = GetComponent<NavMeshAgent>();

        if (_animator == null)
            _animator = GetComponentInChildren<Animator>();

        if (_animator != null)
            _animator.applyRootMotion = false;

        if (_attackOrigin == null)
            _attackOrigin = transform;

        if (_attackMask == 0)
            _attackMask = LayerMask.GetMask("Player");
    }

    void OnEnable()
    {
        if (_health == null)
            return;

        _health.OnDied += HandleDied;
        _health.OnHealthChanged += HandleHealthChanged;
    }

    void OnDisable()
    {
        if (_health == null)
            return;

        _health.OnDied -= HandleDied;
        _health.OnHealthChanged -= HandleHealthChanged;
    }

    void Start()
    {
        if (_health == null)
        {
            Debug.LogError("Enemy: Missing Health component.");
            return;
        }

        _health.Initialize(_maxHealth, _invincibilityDuration);
        _lastHealth = _health.Current;

        if (_agent != null)
            _agent.stoppingDistance = Mathf.Max(0.1f, _attackRange * 0.9f);

        if (_attackMask == 0)
            Debug.LogWarning("Enemy: Player layer mask is empty. Melee attacks will not hit anything.");
    }

    void Update()
    {
        if (_isDead)
            return;

        if (_isHitStunned)
        {
            if (Time.time >= _hitStunEndsAt)
            {
                _isHitStunned = false;
                if (_agent != null && !_isAttacking)
                    _agent.isStopped = false;
            }
            else
            {
                if (_agent != null)
                {
                    _agent.isStopped = true;
                    _agent.ResetPath();
                }

                SetMoving(false);
                return;
            }
        }

        if (_target == null)
            FindTarget();

        if (_target == null)
        {
            SetMoving(false);
            return;
        }

        Vector3 toTarget = _target.position - transform.position;
        float sqrDistance = toTarget.sqrMagnitude;
        bool inAggroRange = sqrDistance <= _aggroRange * _aggroRange;

        if (!inAggroRange)
        {
            StopChasing();
            return;
        }

        if (_agent != null && !_isAttacking && Time.time >= _nextRepathTime)
        {
            _agent.isStopped = false;
            _agent.SetDestination(_target.position);
            _nextRepathTime = Time.time + _repathInterval;
        }

        bool inAttackRange = sqrDistance <= _attackRange * _attackRange;
        if (inAttackRange && !_isAttacking && Time.time >= _nextAttackTime)
            _attackRoutine = StartCoroutine(AttackRoutine());

        bool moving = _agent != null && !_agent.isStopped && _agent.velocity.sqrMagnitude > 0.05f;
        SetMoving(moving);
        UpdateMoveParameters();
    }

    public void TakeDamage(int amount)
    {
        if (_health == null)
            return;

        _health.TakeDamage(amount);
    }

    IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        _nextAttackTime = Time.time + _attackCooldown;

        if (_agent != null)
            _agent.isStopped = true;

        TriggerAttackAnimation();

        if (_attackFaceDuration > 0f)
            yield return FaceTargetForDuration(_attackFaceDuration);

        if (_attackDamageDelay > 0f)
            yield return new WaitForSeconds(_attackDamageDelay);

        if (!_isDead)
            ApplyMeleeDamage();

        if (_attackRecoverTime > 0f)
            yield return new WaitForSeconds(_attackRecoverTime);

        if (_agent != null && !_isDead)
            _agent.isStopped = false;

        _isAttacking = false;
        _attackRoutine = null;
    }

    void ApplyMeleeDamage()
    {
        if (_attackOrigin == null)
            return;

        Collider[] hits = Physics.OverlapSphere(_attackOrigin.position, _attackRange, _attackMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            IDamageable damageable = hits[i].GetComponentInParent<IDamageable>();
            if (damageable == null)
                continue;

            Component damageableComponent = damageable as Component;
            if (damageableComponent != null && damageableComponent.GetComponentInParent<Enemy>() == this)
                continue;

            if (damageable != this)
            {
                damageable.TakeDamage(_meleeDamage);
                if (_debugDamage)
                    Debug.Log($"Enemy dealt {_meleeDamage} damage to {hits[i].name} at {Time.time:F2}s.");
            }
        }
    }

    void StopChasing()
    {
        if (_agent != null)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }

        SetMoving(false);
    }

    void FindTarget()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            _target = player.transform;
            return;
        }

        PlayerStats stats = FindObjectOfType<PlayerStats>();
        if (stats != null)
            _target = stats.transform;
    }

    void HandleHealthChanged(int current, int max)
    {
        if (current < _lastHealth && current > 0)
        {
            SetTriggerIfExists(_hitTrigger);
            ApplyHitStun();
        }

        _lastHealth = current;
    }

    void HandleDied()
    {
        if (_isDead)
            return;

        _isDead = true;

        if (_attackRoutine != null)
            StopCoroutine(_attackRoutine);

        if (_agent != null)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
            _agent.enabled = false;
        }

        Collider[] colliders = GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = false;

        SetMoving(false);
        SetTriggerIfExists(_dieTrigger);

        OnDied?.Invoke(this);

        StartCoroutine(SinkAndDestroy());
    }

    IEnumerator SinkAndDestroy()
    {
        if (_deathSinkDelay > 0f)
            yield return new WaitForSeconds(_deathSinkDelay);

        if (_deathSinkDuration <= 0f)
        {
            Destroy(gameObject);
            yield break;
        }

        Vector3 start = transform.position;
        Vector3 end = start + Vector3.down * _deathSinkDistance;
        float elapsed = 0f;

        while (elapsed < _deathSinkDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _deathSinkDuration);
            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        Destroy(gameObject);
    }

    void TriggerAttackAnimation()
    {
        bool useLeft = UnityEngine.Random.value < 0.5f;
        string triggerName = useLeft ? _attackLeftTrigger : _attackRightTrigger;

        if (!SetTriggerIfExists(triggerName))
            SetTriggerIfExists(_attackFallbackTrigger);
    }

    void SetMoving(bool isMoving)
    {
        SetBoolIfExists(_isMovingParam, isMoving);
    }

    void UpdateMoveParameters()
    {
        if (_animator == null)
            return;

        if (!HasAnimatorParameter(_moveXParam, AnimatorControllerParameterType.Float) &&
            !HasAnimatorParameter(_moveYParam, AnimatorControllerParameterType.Float))
            return;

        Vector3 velocity = _agent != null ? _agent.velocity : Vector3.zero;
        velocity.y = 0f;

        float maxSpeed = _agent != null && _agent.speed > 0.01f ? _agent.speed : 1f;
        Vector3 local = transform.InverseTransformDirection(velocity);
        float moveX = Mathf.Clamp(local.x / maxSpeed, -1f, 1f);
        float moveY = Mathf.Clamp(local.z / maxSpeed, -1f, 1f);

        SetFloatIfExists(_moveXParam, moveX);
        SetFloatIfExists(_moveYParam, moveY);
    }

    bool SetTriggerIfExists(string trigger)
    {
        if (_animator == null || string.IsNullOrEmpty(trigger))
            return false;

        if (!HasAnimatorParameter(trigger, AnimatorControllerParameterType.Trigger))
            return false;

        _animator.SetTrigger(trigger);
        return true;
    }

    void SetBoolIfExists(string parameter, bool value)
    {
        if (_animator == null || string.IsNullOrEmpty(parameter))
            return;

        if (!HasAnimatorParameter(parameter, AnimatorControllerParameterType.Bool))
            return;

        _animator.SetBool(parameter, value);
    }

    void SetFloatIfExists(string parameter, float value)
    {
        if (_animator == null || string.IsNullOrEmpty(parameter))
            return;

        if (!HasAnimatorParameter(parameter, AnimatorControllerParameterType.Float))
            return;

        _animator.SetFloat(parameter, value);
    }

    void ApplyHitStun()
    {
        if (_hitStunDuration <= 0f || _isDead)
            return;

        _isHitStunned = true;
        _hitStunEndsAt = Time.time + _hitStunDuration;
        _nextAttackTime = Mathf.Max(_nextAttackTime, _hitStunEndsAt);

        if (_attackRoutine != null)
        {
            StopCoroutine(_attackRoutine);
            _attackRoutine = null;
            _isAttacking = false;
        }

        if (_agent != null)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }
    }

    IEnumerator FaceTargetForDuration(float duration)
    {
        if (_target == null)
            yield break;

        float endTime = Time.time + duration;
        while (Time.time < endTime && !_isDead)
        {
            Vector3 toTarget = _target.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(toTarget);

            yield return null;
        }
    }

    bool HasAnimatorParameter(string parameter, AnimatorControllerParameterType type)
    {
        if (_animator == null)
            return false;

        AnimatorControllerParameter[] parameters = _animator.parameters;
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].name == parameter && parameters[i].type == type)
                return true;
        }

        return false;
    }

    void OnValidate()
    {
        _aggroRange = Mathf.Max(0.1f, _aggroRange);
        _attackRange = Mathf.Max(0.1f, _attackRange);
        _attackCooldown = Mathf.Max(0.05f, _attackCooldown);
        _attackFaceDuration = Mathf.Max(0f, _attackFaceDuration);
        _repathInterval = Mathf.Max(0.05f, _repathInterval);

        if (_attackMask == 0)
            _attackMask = LayerMask.GetMask("Player");

        if (_attackOrigin == null)
            _attackOrigin = transform;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, _aggroRange);

        Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
        Vector3 origin = _attackOrigin != null ? _attackOrigin.position : transform.position;
        Gizmos.DrawWireSphere(origin, _attackRange);
    }
}
