using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class WeaponHudView : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] Sprite _idleSprite;
    [SerializeField] Sprite _fireSprite;
    [SerializeField] float _fireSwapSeconds = 0.1f;

    [Header("Fallback (Resources)")]
    [SerializeField] string _idleResourcePath = "UI/Weapons/shotgun-normal";
    [SerializeField] string _fireResourcePath = "UI/Weapons/shotgun-shoot";

    Image _weaponImage;
    WeaponController _weaponController;
    WeaponBase _weapon;
    Coroutine _fireRoutine;

    void Awake()
    {
        _weaponImage = GetComponent<Image>();
        if (_weaponImage == null)
            Debug.LogWarning("WeaponHudView: Missing Image component.");
    }

    void OnEnable()
    {
        LoadFallbackSpritesIfNeeded();
        ApplyIdleSprite();

        _weaponController = FindObjectOfType<WeaponController>();
        if (_weaponController != null)
        {
            _weaponController.OnWeaponEquipped += HandleWeaponEquipped;
            HandleWeaponEquipped(_weaponController.CurrentWeapon);
        }
        else
        {
            AttachWeapon(FindObjectOfType<WeaponBase>());
        }
    }

    void OnDisable()
    {
        if (_weaponController != null)
            _weaponController.OnWeaponEquipped -= HandleWeaponEquipped;

        DetachWeapon();
    }

    void HandleWeaponEquipped(WeaponBase weapon)
    {
        DetachWeapon();
        AttachWeapon(weapon);
        ApplyIdleSprite();
    }

    void AttachWeapon(WeaponBase weapon)
    {
        _weapon = weapon;
        if (_weapon != null)
            _weapon.Fired += HandleFired;
    }

    void DetachWeapon()
    {
        if (_weapon != null)
            _weapon.Fired -= HandleFired;

        _weapon = null;
    }

    void HandleFired()
    {
        if (_weaponImage == null || _fireSprite == null)
            return;

        if (_fireRoutine != null)
            StopCoroutine(_fireRoutine);

        _fireRoutine = StartCoroutine(FireFlash());
    }

    IEnumerator FireFlash()
    {
        _weaponImage.sprite = _fireSprite;
        yield return new WaitForSeconds(_fireSwapSeconds);
        ApplyIdleSprite();
        _fireRoutine = null;
    }

    void ApplyIdleSprite()
    {
        if (_weaponImage == null || _idleSprite == null)
            return;

        _weaponImage.sprite = _idleSprite;
    }

    void LoadFallbackSpritesIfNeeded()
    {
        if (_idleSprite == null && !string.IsNullOrEmpty(_idleResourcePath))
            _idleSprite = Resources.Load<Sprite>(_idleResourcePath);

        if (_fireSprite == null && !string.IsNullOrEmpty(_fireResourcePath))
            _fireSprite = Resources.Load<Sprite>(_fireResourcePath);
    }
}
