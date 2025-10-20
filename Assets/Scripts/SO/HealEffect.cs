using UnityEngine;

[CreateAssetMenu(fileName = "HealEffect", menuName = "Scriptable Objects/Effect/HealEffect")]
public class HealEffect : Effect
{
    public int healAmount;

    public override void Apply(GameObject user, GameObject target)
    {
        if (user.TryGetComponent(out PlayerStatus player))
        {
            player.currentHP += healAmount;
            player.currentHP = Mathf.Clamp(player.currentHP, 0, player.maxHP);
            player.UpdateHPBar();
            Debug.Log($"{healAmount} 回復！");
        }
    }
}
