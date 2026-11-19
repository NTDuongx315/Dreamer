using UnityEngine;

public class Skill_ObjectTimeEcho : Skill_ObjectBase
{
    [SerializeField] private GameObject onDeathVfx;
    [SerializeField] private LayerMask whatIsGround;
    private Skill_TimeEcho echoManager;
    
    public int maxAttack { get; private set; }
    private int attackCount = 0;

    public void SetupTimeEcho(Skill_TimeEcho echoManager)
    {
        this.echoManager = echoManager;
        maxAttack = echoManager.GetMaxAttack();
        playerStats = echoManager.player.stat;
        damageScale = echoManager.damageScaleData;
        
        FlipToTarget();
        anim.SetBool("canAttack", maxAttack > 0);
        Invoke(nameof(HandleDestroy), echoManager.GetTimeEchoDuration());
    }
    private void Update()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    private void FlipToTarget()
    {
        Transform target = FindClosestTarget();
        if (target != null && target.transform.position.x < transform.position.x)
            transform.Rotate(0, 180, 0);
    }

    public void PerformAttack()
    {
        DamageEnemiesInRadius(targetPosition, 1);

        if (!targetGotHit) return;
        
        bool canDuplicate = Random.value < echoManager.GetDuplicateChance();
        float xOffset = transform.position.x < lastTarget.position.x ? 1 : -1;
        
        if(canDuplicate)
            echoManager.CreateTimeEcho(lastTarget.position + new Vector3(xOffset,0));
    }

    public void HandleDestroy()
    {
        Instantiate(onDeathVfx, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void StopHorizontalMovement()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 1.5f, whatIsGround);

        if (hit.collider != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
}
