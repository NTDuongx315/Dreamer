using UnityEngine;

public class Skill_DomainExpansion : Skill_Base
{
    [SerializeField] private GameObject domainPrefab;
    
    [Header("Slowing Down Upgrade")]
    [SerializeField] private float slowDownPercent = .8f;
    [SerializeField] private float slowdownDuration = 5;

    [Header("Spell Cast")] 
    [SerializeField] private float spellCastingDomainSlowDownPercent = 1;
    [SerializeField] private float spellCastingDuration = 8;
     
    [Header("Domain Deatials")]
    public float maxScale = 13;
    public float expandSpeed = 3;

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
    
    public void CreateDomain()
    {
        GameObject domain = Instantiate(domainPrefab,transform.position,Quaternion.identity);
        domain.GetComponent<Skill_ObjectDomainExpansion>().SetupDomain(this);
    }
}
