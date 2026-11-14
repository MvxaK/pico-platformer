using UnityEngine;

public class Heart : Hazard
{
    protected override void OnHitPlayer(Health p)
    {
        int healAmount = itemData != null ? itemData.value : 1;
        p.Heal(healAmount);
        Destroy(gameObject);
    }
}