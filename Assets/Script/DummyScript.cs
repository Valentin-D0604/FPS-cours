using System;
using UnityEngine;
using System.Collections;
using TMPro;
using Random = UnityEngine.Random;

public class DummyScript : MonoBehaviour
{
    [SerializeField] private HealthSystem health;
    [SerializeField] private Canvas Life;
    [SerializeField] private TMP_Text LifeText;
    
    [Header("Customizable Options")]
    public float minTime;
    public float maxTime;
    
    [Header("Animations")]
    public AnimationClip targetUp;
    public AnimationClip targetDown;
    
    float randomTime;
    bool routineStarted = false;
    
    public bool isHit = false;

    public void Start()
    {
        UpdateLifeBar();
    }

    public void UpdateLifeBar()
    {
        Life.transform.position = this.transform.position;
        LifeText.SetText(health.CurrentHp.ToString());
    }
    
    public void Hit()
    {
        isHit = true;
    }
    
    private IEnumerator DelayTimer () {
        yield return new WaitForSeconds(randomTime);
        gameObject.GetComponent<Animation>().clip = targetUp;
        gameObject.GetComponent<Animation>().Play();
        isHit = false;
        routineStarted = false;
    }
    
    public void Damage(float damage)
    {
        health.Damage(damage);
        Hit();
        UpdateLifeBar();
    }
    
    private void Update () {
        randomTime = Random.Range (minTime, maxTime);
        if (isHit == true) 
        {
            if (routineStarted == false) 
            {
                gameObject.GetComponent<Animation>().clip = targetDown;
                gameObject.GetComponent<Animation>().Play();
                
                StartCoroutine(DelayTimer());
                routineStarted = true;
            } 
        }
    }
}
