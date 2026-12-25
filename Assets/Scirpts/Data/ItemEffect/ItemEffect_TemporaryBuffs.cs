using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Item effect data - Temporary Buffs", menuName = "RPG Setup/ Item Data/ Item Effect/ Temporary Buffs")]
public class ItemEffect_TemporaryBuffs : ItemEffect_DataSO
{
    [SerializeField] private BuffDataSO[] buffs;
    [SerializeField] private float duration;
    [SerializeField] private string source = Guid.NewGuid().ToString();
    

    public override bool CanBeUse(Player player)
    {
        if (player.stats.CanApplyBuff(source))
        {
            this.player = player;
            return true;
        }
        else
        {
            Debug.Log("same buff effect cannot be applied twice");
            return false;
        }
    }

    public override void ExecuteEffect()
    {   
        player.stats.ApplyBuff(buffs, duration, source);
        player = null;
    }
}
