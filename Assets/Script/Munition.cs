using UnityEngine;

public class Munition : MonoBehaviour
{
    [SerializeField] public float lifeTime;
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
        if (other.transform.gameObject.GetComponentInChildren<TargetScript>())
            other.transform.gameObject.GetComponentInChildren<TargetScript>().isHit = true;
        
        //Destroy(gameObject);
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.gameObject.GetComponentInChildren<TargetScript>())
            collision.transform.gameObject.GetComponentInChildren<TargetScript>().isHit = true;
        
        //Destroy(gameObject);
    }
}
