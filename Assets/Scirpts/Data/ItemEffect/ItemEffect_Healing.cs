using UnityEngine;

[CreateAssetMenu(fileName = "Item effect data - heal", menuName = "RPG Setup/ Item Data/ Item Effect/ Heal effect")]
public class ItemEffect_Healing : ItemEffect_DataSO
{
    [SerializeField] private float healPercent = .1f;
    
    public override void ExecuteEffect()
    {
        Player player = FindFirstObjectByType<Player>();
        
        float healAmount = player.stats.GetMaxHealth() * healPercent;
        
        player.health.IncreaseHealth(healAmount);
    }
}
