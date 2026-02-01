using System;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class WeaponController : MonoBehaviour
{
    [SerializeField] WeaponBase _startingWeapon;
    [SerializeField] WeaponBase[] _weaponSlots = new WeaponBase[0];
    [SerializeField] bool _debugInput;

    PlayerController _player;
    InputSystem_Actions _input;
    WeaponBase _currentWeapon;
    bool _wasAttackHeld;

    public WeaponBase CurrentWeapon => _currentWeapon;
    public event Action<WeaponBase> OnWeaponEquipped;

    void Awake()
    {
        _player = GetComponent<PlayerController>();
    }

    void OnEnable()
    {
        _input = _player != null ? _player.InputActions : null;
        if (_player == null)
            Debug.LogError("WeaponController requires PlayerController on the same GameObject.");

        if (_input != null)
            _input.Enable();
    }

    void Start()
    {
        if (_startingWeapon != null)
            Equip(_startingWeapon);
        else if (_weaponSlots.Length > 0)
            Equip(_weaponSlots[0]);

        if (_debugInput)
            Debug.Log($"WeaponController equipped: {(_currentWeapon != null ? _currentWeapon.name : "none")}");
    }

    void Update()
    {
        if (_input == null && _player != null)
        {
            _input = _player.InputActions;
            if (_input != null)
                _input.Enable();
        }

        if (_input == null || _currentWeapon == null)
            return;

        bool attackHeld = _input.Player.Attack.IsPressed();

        if (_debugInput && attackHeld != _wasAttackHeld)
            Debug.Log(attackHeld ? "Attack pressed" : "Attack released");

        if (attackHeld)
            _currentWeapon.OnTriggerHeld();
        else if (_wasAttackHeld)
            _currentWeapon.OnTriggerReleased();

        _wasAttackHeld = attackHeld;
    }

    public void Equip(WeaponBase weapon)
    {
        if (weapon == _currentWeapon)
            return;

        if (_currentWeapon != null)
            _currentWeapon.OnUnequip();

        _currentWeapon = weapon;

        if (_currentWeapon != null)
            _currentWeapon.OnEquip();

        OnWeaponEquipped?.Invoke(_currentWeapon);
    }
}
