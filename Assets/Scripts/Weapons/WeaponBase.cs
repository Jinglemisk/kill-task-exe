using System;
using UnityEngine;

public enum WeaponCategory
{
    Ranged,
    Melee
}

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] string _weaponName = "Weapon";
    [SerializeField] float _fireInterval = 0.3f;
    [SerializeField] float _effectiveRange = 10f;
    [SerializeField] bool _isAutomatic = true;

    public string WeaponName => _weaponName;
    public float FireInterval => _fireInterval;
    public float EffectiveRange => _effectiveRange;
    public bool IsAutomatic => _isAutomatic;

    public abstract WeaponCategory Category { get; }

    public event Action Fired;

    public virtual void OnEquip() {}
    public virtual void OnUnequip() {}
    public virtual void OnTriggerHeld() {}
    public virtual void OnTriggerReleased() {}

    protected void RaiseFired()
    {
        Fired?.Invoke();
    }
}
