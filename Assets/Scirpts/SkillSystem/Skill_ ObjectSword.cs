using System;
using UnityEngine;

public class Skill_ObjectSword : Skill_ObjectBase
{
    protected Skill_SwordThrow swordManager;
    protected Rigidbody2D rb;

    protected Transform player;
    protected bool shouldComeBack;
    protected float combackSpeed = 20;
    protected float maxAllowDistance = 20;

    protected virtual void Update()
    {
        transform.right = rb.linearVelocity;
        HandleComeback();
    }

    public void GetSwordBackToPlayer() => shouldComeBack = true;

    public virtual void SetupSword(Skill_SwordThrow swordManager, Vector2 direction)
    {
        player = swordManager.transform.root;
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction;
        
        this.swordManager = swordManager;

        playerStats = swordManager.player.stat;
        damageScale = swordManager.damageScaleData;
    }

    protected void HandleComeback()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        
        if (distance >= maxAllowDistance) 
            GetSwordBackToPlayer();
        
        if (!shouldComeBack) return;
        
        transform.position = Vector2.MoveTowards(transform.position, player.position, combackSpeed * Time.deltaTime);
        
        if(distance < 0.3f)
            Destroy(gameObject);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        StopSword(collision);
        DamageEnemiesInRadius(transform, 1);
    }

    protected void StopSword(Collider2D collision)
    {
        rb.simulated = false;
        transform.parent = collision.transform;
    }
}
