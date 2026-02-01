using UnityEngine;

public class RangedWeapon : WeaponBase
{
    [Header("Ranged")]
    [SerializeField] Transform _firePoint;
    [SerializeField] LayerMask _hitMask;
    [SerializeField] int _damage = 10;
    [SerializeField] bool _drawDebugRay = true;
    [SerializeField] float _debugRayDuration = 0.1f;
    [SerializeField] Color _debugRayColor = Color.red;
    [SerializeField] bool _debugFire;

    [Header("Accuracy")]
    [SerializeField] float _maxMoveSpreadAngle = 3f;
    [SerializeField] float _speedForMaxSpread = 8f;

    [Header("Camera Kick (Cosmetic)")]
    [SerializeField] Transform _kickTransform;
    [SerializeField] float _kickDistance = 0.05f;
    [SerializeField] float _kickReturnSpeed = 12f;
    [SerializeField] float _kickMaxAccumulation = 0.15f;

    float _nextFireTime;
    bool _triggerHeld;
    Vector3 _lastShotOrigin;
    Vector3 _lastShotDirection;
    float _lastShotTime;
    float _currentKick;
    Vector3 _kickBaseLocalPos;
    CharacterController _characterController;

    public override WeaponCategory Category => WeaponCategory.Ranged;

    void Start()
    {
        if (_firePoint == null)
        {
            Camera cam = Camera.main;
            _firePoint = cam != null ? cam.transform : transform;
        }

        if (_kickTransform == null)
            _kickTransform = _firePoint;

        if (_kickTransform != null)
            _kickBaseLocalPos = _kickTransform.localPosition;

        _characterController = GetComponentInParent<CharacterController>();

        if (_hitMask == 0)
            _hitMask = LayerMask.GetMask("Enemy");

        if (_hitMask == 0)
            Debug.LogWarning("RangedWeapon: Enemy layer mask is empty. Shots will not hit anything.");
    }

    public override void OnTriggerHeld()
    {
        if (!IsAutomatic && _triggerHeld)
            return;

        _triggerHeld = true;

        if (Time.time < _nextFireTime)
            return;

        _nextFireTime = Time.time + FireInterval;
        FireHitscan();
    }

    public override void OnTriggerReleased()
    {
        _triggerHeld = false;
    }

    void FireHitscan()
    {
        Vector3 origin = _firePoint.position;
        Vector3 direction = GetSpreadDirection(_firePoint.forward);

        if (Physics.Raycast(origin, direction, out RaycastHit hit, EffectiveRange, _hitMask, QueryTriggerInteraction.Ignore))
        {
            IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
            if (damageable != null)
                damageable.TakeDamage(_damage);
        }

        if (_drawDebugRay)
            Debug.DrawRay(origin, direction * EffectiveRange, _debugRayColor, _debugRayDuration);

        _lastShotOrigin = origin;
        _lastShotDirection = direction;
        _lastShotTime = Time.time;
        ApplyKick();
        RaiseFired();

        if (_debugFire)
            Debug.Log($"RangedWeapon fired from {origin}");
    }

    void LateUpdate()
    {
        if (_kickTransform == null)
            return;

        _currentKick = Mathf.MoveTowards(_currentKick, 0f, _kickReturnSpeed * Time.deltaTime);
        _kickTransform.localPosition = _kickBaseLocalPos + Vector3.back * _currentKick;
    }

    Vector3 GetSpreadDirection(Vector3 forward)
    {
        if (_characterController == null)
            return forward;

        Vector3 velocity = _characterController.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;
        float t = _speedForMaxSpread > 0f ? Mathf.Clamp01(speed / _speedForMaxSpread) : 0f;
        float spreadAngle = Mathf.Lerp(0f, _maxMoveSpreadAngle, t);

        if (spreadAngle <= 0f)
            return forward;

        Vector2 spread = Random.insideUnitCircle * spreadAngle;
        Quaternion spreadRotation = Quaternion.Euler(spread.y, spread.x, 0f);
        return spreadRotation * forward;
    }

    void ApplyKick()
    {
        if (_kickTransform == null)
            return;

        _currentKick = Mathf.Min(_currentKick + _kickDistance, _kickMaxAccumulation);
    }

    void OnValidate()
    {
        if (_hitMask == 0)
            _hitMask = LayerMask.GetMask("Enemy");

        if (_firePoint == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam == null)
                cam = Camera.main;
            if (cam != null)
                _firePoint = cam.transform;
        }

        if (_kickTransform == null)
            _kickTransform = _firePoint;

        if (_kickTransform != null)
            _kickBaseLocalPos = _kickTransform.localPosition;
    }

    void OnDrawGizmos()
    {
        if (!_drawDebugRay || !Application.isPlaying)
            return;

        if (Time.time - _lastShotTime > _debugRayDuration)
            return;

        if (_lastShotDirection == Vector3.zero)
            return;

        Gizmos.color = _debugRayColor;
        Gizmos.DrawLine(_lastShotOrigin, _lastShotOrigin + _lastShotDirection * EffectiveRange);
    }
}
