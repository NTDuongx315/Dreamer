using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Entity_Stats : MonoBehaviour
{
    public Stat_SetupSO defaultStatSetup;
    
    public Stat_ResourceGroup resources;
    public Stat_OffensiveGroup offense;
    public Stat_DeffenseGroup deffense;
    public Stat_MajorGroup major;

    protected virtual void Awake()
    {
       
    }

    public AttackData GetAttackData(DamageScaleData scaleData) => new AttackData(this, scaleData);
    
    public float GetMaxHealth()
    {
        float baseMaxHealth = resources.maxHealth.GetValue();
        float bonusMaxHealth = major.vitality.GetValue() * 5;
        
        float totalMaxHealth = baseMaxHealth + bonusMaxHealth;
        return totalMaxHealth;
    }
    
    public float GetEvasion()
    {
        float baseEvasion = deffense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * .5f;
        
        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 75;
        
        float finalEvasion = Math.Clamp(totalEvasion, 0, evasionCap);
        return finalEvasion;
    }

    public float GetBaseDamage() => offense.damage.GetValue() + major.strength.GetValue();
    
    public float GetCritChance() => offense.critRate.GetValue() + (major.agility.GetValue() * .3f);
    
    public float GetCritDamage() => (offense.critDamage.GetValue() + major.strength.GetValue() * .5f);
    
    public float GetDamage(out bool isCrit, float physicScale)
    {
        float totalBaseDamage = GetBaseDamage();
        
        float totalCritChance = GetCritChance();

        float totalCritDamage = GetCritDamage();

        isCrit = Random.Range(0,100) < totalCritChance;
        float outputDamage = isCrit ? totalBaseDamage * totalCritDamage : totalBaseDamage;
        return outputDamage;
    }

    public float GetElementalDamage(out ElementalType elementalType, float elementScale)
    {
        float fireDamage = offense.fireDamage.GetValue();
        float iceDamage = offense.iceDamage.GetValue();
        float lightningDamage = offense.lightningDamage.GetValue();
        float bonusElementalDamage = major.intelligence.GetValue();

        float highestDamage = fireDamage;
        elementalType = ElementalType.Fire;
        
        if(iceDamage > highestDamage)
        {
            highestDamage = iceDamage;
            elementalType = ElementalType.Ice;
        }
        
        if(lightningDamage > highestDamage)
        {
            highestDamage = lightningDamage;
            elementalType = ElementalType.Lightning;
        }

        if (highestDamage <= 0)
        {
            elementalType = ElementalType.None;
            return 0;
        }
        
        // ý tưởng bonus elemental là lấy full power của elementPower hiện tại và cộng thêm với 50% power của những elementPower khác
        float bonusFire = (elementalType == ElementalType.Fire) ? 0 : fireDamage * .5f;
        float bonusIce = (elementalType == ElementalType.Ice) ? 0 : iceDamage * .5f;
        float bonusLightning = (elementalType == ElementalType.Lightning) ? 0 : lightningDamage * .5f;
        
        float weakerElementDamage = bonusFire + bonusIce + bonusLightning;
        float finalDamage = highestDamage + weakerElementDamage + bonusElementalDamage;
        return finalDamage * elementScale;
    }

    public float GetBaseArmor() => deffense.armor.GetValue() + major.vitality.GetValue();

    public float GetArmorMitigation(float armorReduction)
    {
        float totalArmor = GetBaseArmor();
        
        float reductionMultiplier = Mathf.Clamp(1 - armorReduction, 0, 1);
        float effectiveArmor = totalArmor * reductionMultiplier;
        
        float mitigation = effectiveArmor / (effectiveArmor + 100);
        float mitigationCap = .85f;
        
        float finalArmor = Math.Clamp(mitigation, 0, mitigationCap);
        return finalArmor;
    }
    
    public float GetArmorReduction()
    {
        float finalReduction = offense.armorReduction.GetValue() / 100;
        return finalReduction;
    }

    public float GetElementalResist(ElementalType element)
    {
        float baseResistance = 0;
        float bonusResistance = major.intelligence.GetValue() * .5f;

        switch (element)
        {
            case ElementalType.Fire:
                baseResistance = deffense.fireResist.GetValue();
                break;
            case ElementalType.Ice:
                baseResistance = deffense.iceResist.GetValue();
                break;
            case ElementalType.Lightning:
                baseResistance=deffense.lightningResist.GetValue();
                break;
        }
        
        float resistance = baseResistance + bonusResistance;
        float resistanceCap = 75f;
        
        float finalResistance = Mathf.Clamp(resistance, 0, resistanceCap);
        return finalResistance / 100f; // Convert percentage to 0-1 multiplier
    }

    public Stat GetStatByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return resources.maxHealth;
            case StatType.HealthRegen: return resources.healthRegen;

            case StatType.Strength: return major.strength;
            case StatType.Agility: return major.agility;
            case StatType.Intelligence: return major.intelligence;
            case StatType.Vitality: return major.vitality;

            case StatType.AttackSpeed: return offense.attackSpeed;
            case StatType.Damage: return offense.damage;
            case StatType.CritChance: return offense.critRate;
            case StatType.CritPower: return offense.critDamage;
            case StatType.ArmorReduction: return offense.armorReduction;

            case StatType.FireDamage: return offense.fireDamage;
            case StatType.IceDamage: return offense.iceDamage;
            case StatType.LightningDamage: return offense.lightningDamage;

            case StatType.Armor: return deffense.armor;
            case StatType.Evasion: return deffense.evasion;

            case StatType.IceResistance: return deffense.iceResist;
            case StatType.FireResistance: return deffense.fireResist;
            case StatType.LightningResistance: return deffense.lightningResist;

            default:
                Debug.LogWarning($"StatType {type} not implemented yet.");
                return null;
        }
    }
    
    [ContextMenu("Update Default Stats")]
    public void ApplyDefaultStatSetup()
    {
        if (defaultStatSetup == null)
        {
            Debug.Log("No default stat setup assigned");
            return;
        }

        resources.maxHealth.SetBaseValue(defaultStatSetup.maxHealth);
        resources.healthRegen.SetBaseValue(defaultStatSetup.healthRegen);

        major.strength.SetBaseValue(defaultStatSetup.strength);
        major.agility.SetBaseValue(defaultStatSetup.agility);
        major.intelligence.SetBaseValue(defaultStatSetup.intelligence);
        major.vitality.SetBaseValue(defaultStatSetup.vitality);

        offense.attackSpeed.SetBaseValue(defaultStatSetup.attackSpeed);
        offense.damage.SetBaseValue(defaultStatSetup.damage);
        offense.critRate.SetBaseValue(defaultStatSetup.critChance);
        offense.critDamage.SetBaseValue(defaultStatSetup.critPower);
        offense.armorReduction.SetBaseValue(defaultStatSetup.armorReduction);

        offense.iceDamage.SetBaseValue(defaultStatSetup.iceDamage);
        offense.fireDamage.SetBaseValue(defaultStatSetup.fireDamage);  
        offense.lightningDamage.SetBaseValue(defaultStatSetup.lightningDamage);

        deffense.armor.SetBaseValue(defaultStatSetup.armor);
        deffense.evasion.SetBaseValue(defaultStatSetup.evasion);

        deffense.iceResist.SetBaseValue(defaultStatSetup.iceResistance);
        deffense.fireResist.SetBaseValue(defaultStatSetup.fireResistance);
        deffense.lightningResist.SetBaseValue(defaultStatSetup.lightningResistance);
    }
}
