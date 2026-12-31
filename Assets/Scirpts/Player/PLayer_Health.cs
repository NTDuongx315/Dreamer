using System;
using UnityEngine;

public class PLayer_Health : Entity_Health
{
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.M))
            Die();
    }

    protected override void Die()
    {
        base.Die();
        //GameManager.instance.SetLastPlayerPosition(transform.position);
        GameManager.instance.RestartScene();
    }
}
