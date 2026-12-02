using UnityEngine;

public class WeaponARScript : WeaponScript
{
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem ShootParticle;
    [SerializeField] private InputController inputs;

    [Header("Reload")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private string characterActionsLayer = "Layer Actions";
    [SerializeField] private string reloadState = "Reload";
    [SerializeField] private string reloadEmptyState = "Reload Empty";

    [Header("Casing")]
    [SerializeField] private GameObject prefabCasing;
    [SerializeField] private Transform socketEjection;

    private bool _isReloading;

    void Update()
    {
        if (inventory.equipped != this) return;
        if (inputs.attackPressed) Fire();
        if (inputs.ReloadPressed) Reload();
    }

    private void OnDisable()
    {
        _isReloading = false;
    }
    
    public override void Reload()
    {
        if (_isReloading || _currentAmmo >= _maxAmmo) return;

        _isReloading = true;
        PlayAnimation(HasAmmunition() ? reloadState : reloadEmptyState);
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

    #region Animation Events
    private void OnAmmunitionFill(int amount = 0)
    {
        _currentAmmo = amount != 0 ? Mathf.Clamp(_currentAmmo + amount, 0, _maxAmmo) : _maxAmmo;
    }

    private void OnAnimationEndedReload()
    {
        _isReloading = false;
        RedrawAmmotext();
    }

    private void OnEjectCasing()
    {
        if (prefabCasing != null && socketEjection != null)
            Instantiate(prefabCasing, socketEjection.position, socketEjection.rotation);
    }
    #endregion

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
        Debug.Log(_currentAmmo);
        ShootParticle.Play();

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, MaxDistance))
        {
            if (hit.transform.gameObject.GetComponentInChildren<TargetScript>())
            {
                hit.transform.gameObject.GetComponentInChildren<TargetScript>().isHit = true;
            }
        } else
        {
            Debug.DrawRay(ray.origin, ray.direction * MaxDistance, Color.red);
        }
        
        RedrawAmmotext();
    }
}