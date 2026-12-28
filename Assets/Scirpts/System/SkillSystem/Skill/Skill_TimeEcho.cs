using UnityEngine;

public class Skill_TimeEcho : Skill_Base
{
    [SerializeField] private GameObject timeEchoPrefab;
    [SerializeField] private float timeEchoDuration;

    [Header("Attack Update")] [SerializeField]
    private int maxAttack = 3;

    [SerializeField] private float duplicateChance = .3f;

    [Header("Healwisp Upgrades")] [SerializeField]
    private float damagePercentHeal = .3f;

    [SerializeField] private float cooldownReducedInSeconds;

    public float GetPercentDamageHealed()
    {
        if (!ShouldBeWisp())
            return 0;
        return damagePercentHeal;
    }

    public float GetCooldownReducedInSeconds()
    {
        if (upgradeType != SkillUpgradeType.TimeEcho_CooldownWisp)
            return 0;
        return cooldownReducedInSeconds;
    }

    public bool CanRemoveNegativeEffects()
    {
        return upgradeType == SkillUpgradeType.TimeEcho_CleanseWisp;
    }

    public bool ShouldBeWisp()
    {
        return upgradeType == SkillUpgradeType.TimeEcho_CleanseWisp
               || upgradeType == SkillUpgradeType.TimeEcho_HealWisp
               || upgradeType == SkillUpgradeType.TimeEcho_CooldownWisp;
    }

    public float GetDuplicateChance()
    {
        if (upgradeType != SkillUpgradeType.TimeEcho_ChanceToDuplicate)
            return 0;
        return duplicateChance;
    }

    public int GetMaxAttack()
    {
        if (upgradeType == SkillUpgradeType.TimeEcho_ChanceToDuplicate
            || upgradeType == SkillUpgradeType.TimeEcho_SingleAttack
            || upgradeType == SkillUpgradeType.Domain_EchoSpam)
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
        SetSkillOnCooldown();
    }

    public void CreateTimeEcho(Vector3? targetPosition = null, bool forceAttack = false)
    {
        Vector3 position = targetPosition ?? transform.position;

        GameObject timeEcho = Instantiate(timeEchoPrefab, position, Quaternion.identity);
        timeEcho.GetComponent<Skill_ObjectTimeEcho>().SetupTimeEcho(this, forceAttack);
    }
}
