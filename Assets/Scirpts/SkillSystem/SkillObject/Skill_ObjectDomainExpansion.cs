using System;
using Unity.Mathematics;
using UnityEngine;

public class Skill_ObjectDomainExpansion : Skill_ObjectBase
{
    private Skill_DomainExpansion domainManager;
    private float maxScale = 15;
    private float expandSpeed = 2;
    private float domainDuration = 5;
    private float slowdownPercent = .9f;

    private Vector3 targetScale;
    private bool isShrinking;
    // private Transform[] targets;

    public void SetupDomain(Skill_DomainExpansion domainManager)
    {
        this.domainManager = domainManager;
        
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
        if(isShrinking && sizeDiffer < .1f)
            Destroy(gameObject);
    }

    private void ShrinkDomain()
    {
        targetScale = Vector3.zero;
    }
}
