using UnityEngine;

public class WeaponARScript : MonoBehaviour
{
    [SerializeField] private int _maxAmmo;
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem ShootParticle;
    [SerializeField] private float MaxDistance;
    [SerializeField] private float Damage;
    [SerializeField] private InputController inputs;
    private int _currentAmmo;
    
    void Start()
    {
     _currentAmmo = _maxAmmo;   
    }

    void Update()
    {
        if (inputs.attackPressed || inputs.attackHeld) Fire();
        if (inputs.ReloadPressed) Reload();
    }

    private bool HasAmmunition()
    {
        return _currentAmmo > 0;
    }
    
    public void Reload()
    {
        //Play Reload Animation.
        animator.Play(HasAmmunition() ? "Reload" : "Reload Empty", 0, 0.0f);
        _currentAmmo = _maxAmmo;   
    }

    public void Fire()
    {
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
        

    }
}
