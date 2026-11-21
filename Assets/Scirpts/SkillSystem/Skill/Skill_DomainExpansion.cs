using UnityEngine;

public class Skill_DomainExpansion : Skill_Base
{
    public bool InstantDomain()
    {
        return upgradeType != SkillUpgradeType.Domain_EchoSpam
               && upgradeType != SkillUpgradeType.Domain_ShardSpam;
    }// this function is needed because there are 2 types of domain here. For the first ype, it is the player needs to 
    // enter the domain expand state first which means rising and floating THEN create the domain and activate effect.
    // second type is create a domain instantly and do the effect without enter the domain state  
    
    public void CreateDomain()
    {
        Debug.Log("create domain");
    }
}
