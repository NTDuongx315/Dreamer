using UnityEngine;

public class Skill_TimeEcho : Skill_Base
{
    [SerializeField] private GameObject timeEchoPrefab;
    [SerializeField] private float timeEchoDuration;

    [Header("Attack Update")] 
    [SerializeField] private int maxAttack = 3;
    [SerializeField] private float duplicateChance = .3f;

    public float GetDuplicateChance()
    {
        if(upgradeType != SkillUpgradeType.TimeEcho_ChanceToDuplicate)
            return 0;
        return duplicateChance;
    }
    
    public int GetMaxAttack()
    {
        if (upgradeType == SkillUpgradeType.TimeEcho_ChanceToDuplicate || upgradeType == SkillUpgradeType.TimeEcho_SingleAttack)
            return 1;
        if (upgradeType == SkillUpgradeType.TimeEcho_MultiAttack)
            return maxAttack;
        return 0;
    }

    public float GetTimeEchoDuration()
    {
        return timeEchoDuration;
    }

    public override void TryUseSkill()
    {
        if (!CanUseSkill()) return;
        CreateTimeEcho();
    }

    public void CreateTimeEcho(Vector3? targetPosition = null)
    {
        Vector3 position = targetPosition ?? transform.position;
        
        GameObject timeEcho = Instantiate(timeEchoPrefab, position, Quaternion.identity);
        timeEcho.GetComponent<Skill_ObjectTimeEcho>().SetupTimeEcho(this);
    }
}
