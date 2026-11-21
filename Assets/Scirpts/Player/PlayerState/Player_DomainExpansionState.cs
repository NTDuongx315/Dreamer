using UnityEngine;

public class Player_DomainExpansionState : PlayerState
{
    private Vector2 originalPosition;
    private float originalGravity;
    private float finalRiseDistance;

    private bool isLevitating;
    private bool creatingDomain;
    
    public Player_DomainExpansionState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        originalPosition = player.transform.position;
        originalGravity = rb.gravityScale;
        finalRiseDistance = GetMaxRisingDistance();
        
        player.setVelocity(0, player.riseSpeed);
    }

    public override void Update()
    {
        base.Update();
        if (Vector2.Distance(originalPosition, player.transform.position) >= finalRiseDistance && !isLevitating)
            Levitation();

        if (isLevitating)
        {
            if (stateTimer < 0)
            {
                stateMachine.changeState(player.fallState);
            }
        }
    }

    private void Levitation() //floating on the air setup
    {
        isLevitating = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;

        stateTimer = 2;

        if (!creatingDomain)
        {
            creatingDomain = true;
            skillManager.domainExpansion.CreateDomain();
        }
    }

    public override void Exit()
    {
        base.Exit();
        rb.gravityScale = originalGravity;
        isLevitating = false;
        creatingDomain = false;
    }

    private float GetMaxRisingDistance()
    {
        RaycastHit2D hit = Physics2D.Raycast(player.transform.position, Vector2.up, player.riseDistance, player.whatIsGround);
        return hit.collider != null ? hit.distance - 1 : player.riseDistance;
    }
}
