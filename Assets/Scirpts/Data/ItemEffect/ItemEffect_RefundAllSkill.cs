using UnityEngine;

[CreateAssetMenu(fileName = "Item effect data - Refund all skills", menuName = "RPG Setup/ Item Data/ Item Effect/ Refund all skills")]

public class ItemEffect_RefundAllSkill : ItemEffect_DataSO
{
    public override void ExecuteEffect()
    {
        UI ui = FindFirstObjectByType<UI>();
        ui.skillTreeUI.RefundAllSkills();
    }
}
