using System;
using UnityEngine;

public class Skill_ObjectBase : MonoBehaviour
{
    [SerializeField] private GameObject onHitVfx;
    
    [Space]
    [SerializeField] protected LayerMask whatIsEnemy;
    [SerializeField] protected Transform targetPosition;
    [SerializeField] protected float checkRadius = 1;

    protected Rigidbody2D rb;
    protected Animator anim;
    protected Entity_Stats playerStats;
    protected DamageScaleData damageScale;
    protected ElementalType usedElement;
    protected bool targetGotHit;
    protected Transform lastTarget;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    protected Collider2D[] GetEnemiesAround(Transform t, float radius)
    {
        return Physics2D.OverlapCircleAll(t.position, radius, whatIsEnemy);
    }
    
    protected void DamageEnemiesInRadius(Transform t, float radius)
    {
        //foreach (var target in EnemiesAround(targetPosition, radius))
        foreach (var target in GetEnemiesAround(t, radius))
        {
            IDamagAble damagable = target.GetComponent<IDamagAble>();
            if (damagable == null) continue;

            AttackData attackData = playerStats.GetAttackData(damageScale);

            targetGotHit = damagable.TakeDamage(attackData.physicalDamage, attackData.elementalDamage, attackData.element , transform);
            
            if(attackData.element != ElementalType.None)
                target.GetComponent<Entity_StatusHandler>().ApplyStatusEffect(attackData.element, attackData.effectData);

            if (targetGotHit)
            {
                lastTarget = target.transform;
                Instantiate(onHitVfx, target.transform.position, Quaternion.identity);
            }
            
            usedElement = attackData.element;
        }
    }

    protected Transform FindClosestTarget()
    {
        Transform target = null;
        float closestDistance = Mathf.Infinity;

        foreach (var enemy in GetEnemiesAround(targetPosition, 10))
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                target = enemy.transform;
                closestDistance = distance;
            }
        }
        return target;
    }
    
    protected void OnDrawGizmos()
    {
        if(targetPosition == null) targetPosition = transform;
        Gizmos.DrawWireSphere(transform.position, checkRadius);
    }
}
