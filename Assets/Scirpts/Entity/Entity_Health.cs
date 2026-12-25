using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Entity_Health : MonoBehaviour, IDamagAble
{
    public event Action OnTakingDamage;
    public event Action OnHealthUpdate;
    
    private Slider healthBar;
    private Entity_VFX entityVFX;
    private Entity entity;
    private Entity_Stats entityStats;
    private Entity_DropManager dropManager;

    private bool miniHealthBarActive;
    [SerializeField] protected float currentHealth;
    public bool isDead { get; private set; }
    protected bool canTakeDamage = true;
    
    [Header("Health Regen")] 
    [SerializeField] private float regenInterval = 1;
    [SerializeField] private bool canRegenHealth = true;
    public float lastDamageTaken {get; private set;}
    
    [Header("On Damage KnockBack")]
    [SerializeField] private Vector2 knockbackPower = new Vector2(1.5f, 2.5f);
    [SerializeField] private Vector2 heavyKnockbackPower = new Vector2(7, 7);
    [SerializeField] private float knockBackDuration = .2f;
    [SerializeField] private float heavyKnockbackDuration = .5f;

    [Header("On Heavy Attack")] 
    [SerializeField] private float heavyAttackThreshold = .3f; //percentage of health lose to consider the attack is heavy
    protected virtual void Awake()
    {
        entityVFX = GetComponent<Entity_VFX>();
        entity =  GetComponent<Entity>();
        healthBar = GetComponentInChildren<Slider>();
        entityStats = GetComponent<Entity_Stats>();
        dropManager = GetComponent<Entity_DropManager>();
        SetupHealth();
    }

    private void SetupHealth()
    {
        if(entityStats == null) return;
        currentHealth = entityStats.GetMaxHealth();
        OnHealthUpdate += UpdateHealthBar;
        
        UpdateHealthBar();

        //a function that call a method with the given repeat rate
        InvokeRepeating(nameof(RegenHealth), 0, regenInterval);
    }

    private bool AttackEvaded()
    {
        if(entityStats == null) return false;
        return Random.Range(0, 100) < entityStats.GetEvasion();  
    } 
        

    private void RegenHealth()
    {
        if (!canRegenHealth) return;
        float regenAmount = entityStats.resources.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }

    public void IncreaseHealth(float amount)
    {
        if (isDead) return;
        float newHealth = currentHealth + amount;
        float maxHealth = entityStats.GetMaxHealth();
        
        currentHealth = Mathf.Min(newHealth, maxHealth); // currentHealth return newhealth as newHealth is less than maxHealth
        //but there is a case where newHealth + amount that greater than maxHealth which is not correct so it return maxHealth.
        OnHealthUpdate?.Invoke();
    }
    
    public void ReduceHealth(float damage)
    {
        if(isDead) return;
        currentHealth -= damage;
        
        entityVFX?.PlayOnDamageVFx();
        OnHealthUpdate?.Invoke();
        if (currentHealth <= 0) Die();
    }
    
    public float GetHealthPercent() => currentHealth / entityStats.GetMaxHealth();

    public void SetHealthPercent(float percent)
    {
        currentHealth = entityStats.GetMaxHealth() * Mathf.Clamp01(percent);
        OnHealthUpdate?.Invoke();
    }

    public float GetCurrentHealth() => currentHealth;

    protected virtual void Die()
    {
        isDead = true;
        entity.EntityDeath();
        dropManager.DropItems();
    }
    
    private void UpdateHealthBar()
    {
        if (healthBar == null && healthBar.gameObject.activeSelf == false) return;
        healthBar.value = currentHealth / entityStats.GetMaxHealth();
    }

    public void EnableHealthBar( bool enable) => healthBar?.gameObject.SetActive(enable);
    
    public virtual bool TakeDamage(float damage, float elementalDamage, ElementalType element, Transform damageDealer)
    {
        if (isDead || !canTakeDamage) return false;
        if (AttackEvaded()) return false;
        
        Entity_Stats attackerStat = damageDealer.GetComponent<Entity_Stats>();
        float armorReduction = attackerStat != null ? attackerStat.GetArmorReduction() : 0;

        float mitigation = entityStats != null ? entityStats.GetArmorMitigation(armorReduction) : 0;
        float physicalDamage = damage * (1 - mitigation);
        
        float resistance = entityStats != null ? entityStats.GetElementalResist(element) : 0;
        float elementalDamageTaken = elementalDamage * (1 - resistance);

        TakeKnockback(damageDealer, physicalDamage);
        ReduceHealth(physicalDamage + elementalDamageTaken);
        
        lastDamageTaken = physicalDamage + elementalDamageTaken;
        
        OnTakingDamage?.Invoke();
        
        return true;
    }

    public void SetCanTakeDamage(bool canTakeDamage) => this.canTakeDamage = canTakeDamage;

    private void TakeKnockback(Transform damageDealer, float finalDamage)
    {
        Vector2 knockback = CalculateKnockBack(finalDamage, damageDealer);
        float duration = CalculateDuration(finalDamage);

        entity?.ReceiveKnockback(knockback, duration);
    }
    
    private Vector2 CalculateKnockBack(float damage, Transform damageDealer)
    {
        int direction = transform.position.x > damageDealer.position.x ? 1 : -1; //trên trục tọa dộ x, nếu target bị đánh mà 
                                                //vị trí của nó đang cao hơn dealerdamage ___dealer____target___  thì đương nhiên
                                                //target sẽ bị đanh lùi về phải và ngược lại nếu target đang đứng bên trái
        Vector2 knockback = isHeavyAttacking(damage) ? heavyKnockbackPower : knockbackPower;
        knockback.x = knockback.x * direction;
        return knockback;
    }

    private float CalculateDuration(float damage) =>
        isHeavyAttacking(damage) ? heavyKnockbackDuration : knockBackDuration;

    private bool isHeavyAttacking(float damage)
    {
        if (entityStats == null) return false;
        else 
            return damage / entityStats.GetMaxHealth() >= heavyAttackThreshold;
    }
}
