using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WeaponScript : MonoBehaviour
{
    [SerializeField] public string WeaponName;
    [SerializeField] protected int _maxAmmo;
    [SerializeField] protected float MaxDistance;
    [SerializeField] protected float Damage;
    [SerializeField] protected InventoryManager inventory;
    [SerializeField] protected RuntimeAnimatorController controller;
    [SerializeField] protected GameObject Holder;
    [SerializeField] private TMP_Text AmmoText;

    public RuntimeAnimatorController GetAnimatorController() => controller;
    protected int _currentAmmo;
    
    protected bool HasAmmunition() => _currentAmmo > 0;
    
    void Start()
    {
        _currentAmmo = _maxAmmo;   
    }
    
    public virtual void RedrawAmmotext()
    {
        AmmoText.text = $"{_currentAmmo}/{_maxAmmo}";
    }
    public virtual void Reload()
    {
        _currentAmmo = _maxAmmo;
    }

    public virtual void Fire()
    {
    }
}
