using System.Collections;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

public class WeaponGunScript : WeaponScript
{
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem ShootParticle;
    [SerializeField] private InputController inputs;
    [SerializeField] private GameObject AmmoPrefab;
    [SerializeField] private Transform shootPos;
    
    [Header("Ammo")]
    [SerializeField] private float shootforce;
    [SerializeField] private float Propulsionforce;
    
    [Header("Reload")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private string characterActionsLayer = "Layer Actions";
    [SerializeField] private string reloadState = "Reload";
    [SerializeField] private string reloadEmptyState = "Reload Empty";
    [SerializeField] private float reloadDuration = 2f;
  [SerializeField] private float reloadEmptyDuration = 2f;

    private bool _isReloading;

    private void OnDisable()
    {
        _isReloading = false;
    }
    
    public override void Reload()
    {
        if (_isReloading || _currentAmmo >= _maxAmmo) return;
        StartCoroutine(ReloadRoutine());
        RedrawAmmotext();
    }

    private IEnumerator ReloadRoutine()
    {
        _isReloading = true;

        bool wasEmpty = !HasAmmunition();
        PlayAnimation(wasEmpty ? reloadEmptyState : reloadState);

        yield return new WaitForSeconds(wasEmpty ? reloadEmptyDuration : reloadDuration);
        _currentAmmo = _maxAmmo;
        RedrawAmmotext();
        _isReloading = false;
    }

    private void OnAmmunitionFill(int amount = 0)
    {
        _currentAmmo = amount != 0 ? Mathf.Clamp(_currentAmmo + amount, 0, _maxAmmo) : _maxAmmo;
    }

    private void PlayAnimation(string stateName)
    {
        if (animator != null) animator.Play(stateName, 0, 0.0f);

        if (characterAnimator != null)
        {
            int layer = characterAnimator.GetLayerIndex(characterActionsLayer);
            characterAnimator.Play(stateName, layer, 0.0f);
        }
    }
    
    void Update()
    {
        if (inventory.equipped != this) return;
        if (inputs.attackPressed) Fire();
        if (inputs.ReloadPressed) Reload();
    }
    
    public override void Fire()
    {
        if (_isReloading) return;

        if (_currentAmmo <= 0)
        {
            Reload();
            return;
        }

        const string stateName = "Fire";
         animator.Play(stateName, 0, 0.0f);
        
        _currentAmmo = Mathf.Clamp(_currentAmmo - 1, 0,_maxAmmo);
        ShootParticle.Play();

        GameObject ammo = Instantiate(AmmoPrefab, shootPos.position, shootPos.rotation);
        ammo.GetComponent<Munition>().damage = Damage;
        Rigidbody rb = ammo.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(Camera.main.transform.forward * shootforce, ForceMode.Impulse);
        }
        
        Holder.GetComponent<Rigidbody>().AddForce(-Camera.main.transform.forward * Propulsionforce, ForceMode.Impulse);
        RedrawAmmotext();
    }
}