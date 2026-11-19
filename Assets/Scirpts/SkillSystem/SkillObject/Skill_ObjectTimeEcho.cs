using UnityEngine;

public class Skill_ObjectTimeEcho : Skill_ObjectBase
{
    [SerializeField] private GameObject onDeathVfx;
    [SerializeField] private LayerMask whatIsGround;
    private Skill_TimeEcho echoManager;

    public void SetupTimeEcho(Skill_TimeEcho echoManager)
    {
        this.echoManager = echoManager;

        Invoke(nameof(HandleDestroy), echoManager.GetTimeEchoDuration());
    }
    private void Update()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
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
