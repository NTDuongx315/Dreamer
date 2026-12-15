using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Item effect data - Temporary Buffs", menuName = "RPG Setup/ Item Data/ Item Effect/ Temporary Buffs")]
public class ItemEffect_TemporaryBuffs : ItemEffect_DataSO
{
    [SerializeField] private BuffDataSO[] buffs;
    [SerializeField] private float duration;
    [SerializeField] private string source = Guid.NewGuid().ToString();
    
    private Player_Stats playerStats;

    public override bool CanBeUse()
    {
        if(playerStats == null)
            playerStats = FindFirstObjectByType<Player_Stats>();
        
        if(playerStats.CanApplyBuff(source))
            return true;
        else
        {
            Debug.Log("same buff effect cannot be applied twice");
            return false;
        }
    }

    public override void ExecuteEffect()
    {   
        playerStats.ApplyBuff(buffs, duration, source);
    }
}
