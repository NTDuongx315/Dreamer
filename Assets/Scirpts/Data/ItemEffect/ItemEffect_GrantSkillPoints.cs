using UnityEngine;

[CreateAssetMenu(fileName = "Item effect data - Grant Skill Points", menuName = "RPG Setup/ Item Data/ Item Effect/ Grant Skill Points")]
public class ItemEffect_GrantSkillPoints : ItemEffect_DataSO
{
    [SerializeField] private int skillPoints;

    public override void ExecuteEffect()
    {
        UI ui = FindFirstObjectByType<UI>();
        
        ui.skillTreeUI.AddSkillPoint(skillPoints);
    }
}
