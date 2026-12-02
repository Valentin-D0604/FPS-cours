using UnityEngine;

public class Munition : MonoBehaviour
{
    [SerializeField] public float lifeTime;
    
    public float damage;
    void Start()
    {
        
    }

    void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.gameObject.GetComponentInChildren<DummyScript>())
            other.transform.gameObject.GetComponentInChildren<DummyScript>().Damage(damage);
        
        //Destroy(gameObject);
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.gameObject.GetComponentInChildren<DummyScript>())
            collision.transform.gameObject.GetComponentInChildren<DummyScript>().Damage(damage);
        
        //Destroy(gameObject);
    }
}
