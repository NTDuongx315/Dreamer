using UnityEngine;

public class Skill_ObjectTimeEcho : Skill_ObjectBase
{
    [SerializeField] private float wispMoveSpeed = 15;
    [SerializeField] private GameObject onDeathVfx;
    [SerializeField] private LayerMask whatIsGround;
    private bool shouldMoveToPlayer;
    
    private Transform playerTransform;
    private Skill_TimeEcho echoManager;
    private TrailRenderer wispTrail;
    private Entity_Health playerHealth;
    private Skill_ObjectHealth echoHealth;
    private Player_SkillManager skillManager;
    private Entity_StatusHandler statusHandler;
    
    public int maxAttack { get; private set; }

    public void SetupTimeEcho(Skill_TimeEcho echoManager, bool forceAttack = false)
    {
        this.echoManager = echoManager;
        maxAttack = forceAttack ? 1 : echoManager.GetMaxAttack();
        playerStats = echoManager.player.stats;
        damageScale = echoManager.damageScaleData;
        playerTransform = echoManager.transform.root;
        playerHealth = echoManager.player.health;
        skillManager = echoManager.skillManager;
        statusHandler = echoManager.player.statusHandler;
        
        Invoke(nameof(HandleDestroy), echoManager.GetTimeEchoDuration());
        FlipToTarget();

        echoHealth = GetComponent<Skill_ObjectHealth>();
        wispTrail = GetComponentInChildren<TrailRenderer>();
        wispTrail.gameObject.SetActive(false);
        
        anim.SetBool("canAttack", maxAttack > 0);
    }
    private void Update()
    {
        if(shouldMoveToPlayer) 
            HandleWispMovement();
        else
        {
            anim.SetFloat("yVelocity", rb.linearVelocity.y);
            StopHorizontalMovement();
        }
    }

    private void HandleWispMovement()
    {
        transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, wispMoveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, playerTransform.position) <= .5f)
        {
            HandlePlayerTouch();
            Destroy(gameObject);
        }
    }

    private void HandlePlayerTouch()
    {
        float healAmount = echoHealth.lastDamageTaken * echoManager.GetPercentDamageHealed();
        playerHealth.IncreaseHealth(healAmount);

        float cooldownReduce = echoManager.GetCooldownReducedInSeconds(); 
        skillManager.ReduceAllSkillCooldownBy(cooldownReduce);
        
        if(echoManager.CanRemoveNegativeEffects())
            statusHandler.RemoveAllNegativeEffects();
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

        if (echoManager.ShouldBeWisp())
        {
            TurnIntoWisp();
        }
        else 
            Destroy(gameObject);
    }

    private void TurnIntoWisp()
    {
        shouldMoveToPlayer = true;
        anim.gameObject.SetActive(false);
        wispTrail.gameObject.SetActive(true);
        rb.simulated = false;
    }

    private void StopHorizontalMovement()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 1.5f, whatIsGround);

        if (hit.collider != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
}
