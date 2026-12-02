using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] public float MaxHp = 100;
    [SerializeField] public float CurrentHp = 100;
    void Start()
    {
        CurrentHp = MaxHp;
    }

    public void Damage(float damage)
    {
        CurrentHp -= damage;
        if (CurrentHp <= 0)
        {
            Destroy(gameObject);
            CurrentHp = 0;
        }
    }

    public void Heal(int heal)
    {
        CurrentHp += heal;
        if (CurrentHp > MaxHp) CurrentHp = MaxHp;
    }
    void Update()
    {
        
    }
}
