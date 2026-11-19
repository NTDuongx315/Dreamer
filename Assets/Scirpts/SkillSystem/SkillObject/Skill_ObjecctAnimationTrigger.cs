using System;
using UnityEngine;

public class Skill_ObjecctAnimationTrigger : MonoBehaviour
{
    private Skill_ObjectTimeEcho timeEcho;

    private void Awake()
    {
        timeEcho = GetComponentInParent<Skill_ObjectTimeEcho>();
    }

    private void AttackTrigger()
    {
        if (timeEcho == null) return;
        timeEcho.PerformAttack();
    }

    private void TryTerminate(int currentAttackIndex)
    {
        if (timeEcho == null) return;
        if (currentAttackIndex == timeEcho.maxAttack)
            timeEcho.HandleDestroy();
    }
}
