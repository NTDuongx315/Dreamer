using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    public Player_SkillManager skillManager { get; private set; }
    public Player player { get; private set; }
    public DamageScaleData damageScaleData { get; private set; }
    
    [Header("General Details")] 
    [SerializeField] protected SkillType skillType;
    [SerializeField] protected SkillUpgradeType upgradeType;
    [SerializeField] protected float cooldown;
    private float lastTimeUsed;

    protected virtual void Awake()
    {
        skillManager = GetComponentInParent<Player_SkillManager>();
        lastTimeUsed = lastTimeUsed - cooldown;
        player = GetComponentInParent<Player>();
        damageScaleData = new DamageScaleData();
    }

    public virtual void TryUseSkill()
    {
        
    }

    public void SetSkillUpgrade(Skill_DataSO skillData)
    {
        UpgradeData upgrade = skillData.upgradeData;
        upgradeType = upgrade.upgradeType; //assign upgrade to the skillUpgradeType
        cooldown = upgrade.cooldown;
        damageScaleData = upgrade.damageScale;
        
        player.ui.inGameUI.GetSkillSlot(skillType).SetupSkillSlot(skillData);
        ResetCooldown();
    }

    public virtual bool CanUseSkill()
    {
        if (upgradeType == SkillUpgradeType.None) return false;
        if (OnCoolDown()) return false;
        
        return true;
    }

    protected bool Unlocked(SkillUpgradeType upgradeCheck) => upgradeType == upgradeCheck;
    
    public SkillUpgradeType GetSkillUpgrade() => upgradeType;
    public SkillType GetSkillType() => skillType;
    
    protected bool OnCoolDown() => Time.time < lastTimeUsed + cooldown; // return true when still on cooldown
    
    public void SetSkillOnCooldown()
    {
        player.ui.inGameUI.GetSkillSlot(skillType).StartCooldown(cooldown);
        lastTimeUsed = Time.time;
    }

    // assigned a value to the cooldownReduction so the cooldown can be reduced faster for example, a skill got 4 seconds on cooldown
    // and you consider a function where each hit the enemy will reduce the cooldown time by 0.3 second so the 0.3
    // is what cooldownReduction.
    public void ReduceCooldownBy(float cooldownReduction) => lastTimeUsed = lastTimeUsed + cooldownReduction;

    public void ResetCooldown()
    {
        player.ui.inGameUI.GetSkillSlot(skillType).ResetCooldown();
        lastTimeUsed = Time.time - cooldown; 
    } 
}
