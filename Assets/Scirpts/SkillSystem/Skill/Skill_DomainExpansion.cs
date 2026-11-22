using System.Collections.Generic;
using UnityEngine;

public class Skill_DomainExpansion : Skill_Base
{
    [SerializeField] private GameObject domainPrefab;
    
    [Header("Slowing Down Upgrade")]
    [SerializeField] private float slowDownPercent = .8f;
    [SerializeField] private float slowdownDuration = 5;

    [Header("Spell Cast")] 
    [SerializeField] private int spellToCast = 10; //how many shards should be cast
    [SerializeField] private float spellCastingDomainSlowDownPercent;
    [SerializeField] private float spellCastingDuration;
    private float spellCastTimer;
    private float spellsPerSecond;
    
    [Header("Domain Deatials")]
    public float maxScale = 13;
    public float expandSpeed = 3;

    private List<Enemy> trappedTarget = new List<Enemy>();
    private Transform currentTarget;

    public void DoSpellCast()
    {
        spellCastTimer -= Time.deltaTime;

        if (currentTarget == null) 
            currentTarget = FindTargetInDomain();

        if (currentTarget != null && spellCastTimer <= 0)
        {
            CastSpell(currentTarget);
            spellCastTimer = 1 / spellsPerSecond;
            currentTarget = null;
        }    
    }

    private void CastSpell(Transform target)
    {
        if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
        {
            Vector3 offset = Random.value < .5f ? new Vector2(1, 0) : new Vector2(-1, 0);
            
            skillManager.timeEcho.CreateTimeEcho(target.position + offset);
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
        spellsPerSecond = spellToCast / GetDomainDuration();
        
        GameObject domain = Instantiate(domainPrefab,transform.position,Quaternion.identity);
        domain.GetComponent<Skill_ObjectDomainExpansion>().SetupDomain(this);
    }

    private Transform FindTargetInDomain()
    {
        if (trappedTarget.Count == 0) return null;
        
        int randomIndex = Random.Range(0, trappedTarget.Count);
        Transform target = trappedTarget[randomIndex].transform;

        if (target == null) //why we need this? think about if an enemy dies during the domain then it should not be a target anymore so it should return null and be removed from the list
        {
            trappedTarget.RemoveAt(randomIndex);
            return null;
        }

        return target;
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
        else return spellCastingDuration;
    }

    public float GetSlowDownPercent()
    {
        if (upgradeType == SkillUpgradeType.Domain_SlowingDown)
            return slowDownPercent;
        else return spellCastingDomainSlowDownPercent;
    }
    
    public bool InstantDomain()
    {
        return upgradeType != SkillUpgradeType.Domain_EchoSpam
               && upgradeType != SkillUpgradeType.Domain_ShardSpam;
    }// this function is needed because there are 2 types of domain here. For the first ype, it is the player needs to 
    // enter the domain expand state first which means rising and floating THEN create the domain and activate effect.
    // second type is create a domain instantly and do the effect without enter the domain state  
    
}
