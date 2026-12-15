using System.Collections;
using System.Collections.Generic;
using Mono.Cecil;
using UnityEngine;

public class Player_Stats : Entity_Stats
{
    private List<string> activeBuffs = new List<string>();
    private Inventory_Player inventory;

    protected override void Awake()
    {
        inventory = GetComponent<Inventory_Player>();
    }

    public bool CanApplyBuff(string source)
    {
        return activeBuffs.Contains(source) == false;
    }

    public void ApplyBuff(BuffDataSO[] buffsToApply, float duration, string source)
    {
        StartCoroutine(BuffCo(buffsToApply, duration, source));
    }

    private IEnumerator BuffCo(BuffDataSO[] buffsToApply, float duration, string source)
    {
        activeBuffs.Add(source);

        foreach (var buff in buffsToApply)
        {
            GetStatByType(buff.type).AddModifier(buff.value, source);
        }
        
        yield return new WaitForSeconds(duration);

        foreach (var buff in buffsToApply)
        {
            GetStatByType(buff.type).RemoveModifier(source);
        }
        inventory.TriggerUpdateUI();
        activeBuffs.Remove(source);
    }
}
