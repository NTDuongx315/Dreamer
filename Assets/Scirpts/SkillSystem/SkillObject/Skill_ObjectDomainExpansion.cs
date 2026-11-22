using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Skill_ObjectDomainExpansion : Skill_ObjectBase
{
    private Skill_DomainExpansion domainManager;
    private float expandSpeed = 2;
    private float slowdownPercent;
    private float domainDuration;

    private Vector3 targetScale;
    private bool isShrinking;
    // private Transform[] targets;

    public void SetupDomain(Skill_DomainExpansion domainManager)
    {
        this.domainManager = domainManager;

        domainDuration = domainManager.GetDomainDuration();
        slowdownPercent = domainManager.GetSlowDownPercent();
        float maxScale = domainManager.maxScale;
        expandSpeed = domainManager.expandSpeed;
        
        targetScale = Vector3.one * maxScale;
        Invoke(nameof(ShrinkDomain), domainDuration);
    }

    private void Update()
    {
        HandleScaling();
    }


    private void HandleScaling()
    {
        float sizeDiffer = Mathf.Abs(transform.localScale.x - targetScale.x);
        bool shouldCHangeScale = sizeDiffer > .1f;

        if (shouldCHangeScale) //a function that helps reach the target value by some small transition(shrink up and down) 
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, expandSpeed * Time.deltaTime);
        
        if (isShrinking && sizeDiffer < .1f)
        {
            domainManager.ClearTarget();
            Destroy(gameObject);
        }
    }

    private void ShrinkDomain()
    {
        targetScale = Vector3.zero;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();

        if (enemy == null) return;
        
        domainManager.AddTarget(enemy);
        enemy.EntitySlowDown(domainDuration, slowdownPercent, true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();

        if (enemy == null) return;
        
        enemy.StopSlowDown();
    }
}
