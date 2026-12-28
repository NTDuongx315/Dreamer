using System.Collections.Generic;
using UnityEngine;

public class Skill_DomainExpansion : Skill_Base
{
    [SerializeField] private GameObject domainPrefab;
    
    [Header("Slowing Down Upgrade")]
    [SerializeField] private float slowDownPercent = .8f;
    [SerializeField] private float slowdownDuration = 5;

    [Header("Spell Shard Cast")] 
    [SerializeField] private int shardToCast = 10; //how many shards should be cast
    [SerializeField] private float shardCastDomainSlow;
    [SerializeField] private float shardCastingDuration;
    private float shardCastTimer;
    private float shardsPerSecond;

    [Header("Time Echo Spam Upgrades")] 
    [SerializeField] private int echoesCast = 8;
    [SerializeField] private float echoCastDomainSlow = 1;
    [SerializeField] private float echoCastingDuration = 6;
    [SerializeField] private float healthRestoreWithEcho = .5f;
    
    [Header("Domain Deatials")]
    public float maxScale = 13;
    public float expandSpeed = 3;

    private List<Enemy> trappedTarget = new List<Enemy>();
    private Transform currentTarget;

    public void DoSpellCast()
    {
        shardCastTimer -= Time.deltaTime;

        if (currentTarget == null) 
            currentTarget = FindTargetInDomain();

        if (currentTarget != null && shardCastTimer <= 0)
        {
            CastSpell(currentTarget);
            shardCastTimer = 1 / shardsPerSecond;
            currentTarget = null;
        }    
    }

    private void CastSpell(Transform target)
    {
        if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
        {
            Vector3 offset = Random.value < .5f ? new Vector2(1, 0) : new Vector2(-1, 0);
            
            skillManager.timeEcho.CreateTimeEcho(target.position + offset, true);
        }

        if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
        {
            skillManager.shard.CreateRawShard(target, true);
        }
    }
    
    public void CreateDomain()
    {
        // to avoid the case that the player already finish cast all spell but there is still some more second before the domain shrink,
        // we want to make sure the moment the last spell casted is also the moment the domain started to shrink.
        shardsPerSecond = GetSpellToCast() / GetDomainDuration();
        
        GameObject domain = Instantiate(domainPrefab,transform.position,Quaternion.identity);
        domain.GetComponent<Skill_ObjectDomainExpansion>().SetupDomain(this);
    }

    private Transform FindTargetInDomain()
    {
        trappedTarget.RemoveAll(target => target == null || target.health.isDead);
        
        if(trappedTarget.Count == 0)
            return null;
        
        int randomIndex = Random.Range(0, trappedTarget.Count);
        return trappedTarget[randomIndex].transform;
    }

    public void AddTarget(Enemy target)
    {
        trappedTarget.Add(target);
    }

    public void ClearTarget()
    {
        foreach (var enemy in trappedTarget)
            enemy.StopSlowDown();
        
        trappedTarget = new List<Enemy>();
    }

    public float GetDomainDuration()
    {
        if (upgradeType == SkillUpgradeType.Domain_SlowingDown)
            return slowdownDuration;
        else if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
            return shardCastingDuration;
        else if(upgradeType == SkillUpgradeType.Domain_EchoSpam)
            return echoCastingDuration;
        return 0;
    }

    public float GetSlowDownPercent()
    {
        if (upgradeType == SkillUpgradeType.Domain_SlowingDown)
            return slowDownPercent;
        else if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
            return shardCastDomainSlow;
        else if(upgradeType == SkillUpgradeType.Domain_EchoSpam)
            return echoCastDomainSlow;
        return 0;
    }

    private int GetSpellToCast()
    {
        if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
            return shardToCast;
        else if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
            return echoesCast;
        return 0;
    }
    
    public bool InstantDomain()
    {
        return upgradeType == SkillUpgradeType.Domain_SlowingDown;
    }// this function is needed because there are 2 types of domain here. For the first ype, it is the player needs to 
    // enter the domain expand state first which means rising and floating THEN create the domain and activate effect.
    // second type is create a domain instantly and do the effect without enter the domain state  
    
}
