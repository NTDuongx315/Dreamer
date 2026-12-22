using UnityEngine;

public class Chest : MonoBehaviour, IDamagAble
{
    private Rigidbody2D rb => GetComponent<Rigidbody2D>();
    private Animator anim => GetComponentInChildren<Animator>();
    private Entity_VFX fx => GetComponent<Entity_VFX>();
    private Entity_DropManager dropManager => GetComponent<Entity_DropManager>();
    
    [SerializeField] private bool canDrop = true;
    public bool TakeDamage(float damage, float elementalDamage, ElementalType element, Transform damageDealer)
    {
        if (!canDrop) return false;
        
        canDrop = false;
        dropManager?.DropItems();
        anim.SetBool("open", true);
        fx.PlayOnDamageVFx();
        rb.simulated = false;
        
        return true;
    }
}
