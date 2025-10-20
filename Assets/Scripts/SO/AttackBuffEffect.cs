using UnityEngine;

[CreateAssetMenu(fileName = "AttackBuffEffect", menuName = "Scriptable Objects/Effect/AttackBuffEffect")]
public class AttackBuffEffect : Effect
{
    public float buffMultiplier = 1.5f;
    public float buffDuration = 5f;

    public override void Apply(GameObject user, GameObject target)
    {
        if (user.TryGetComponent(out PlayerStatus player))
        {
            player.StartCoroutine(ApplyBuff(player));
            Debug.Log("攻撃力バフ付与！");
        }
    }

    private System.Collections.IEnumerator ApplyBuff(PlayerStatus player)
    {
        player.damageMultiplier *= buffMultiplier;
        yield return new WaitForSeconds(buffDuration);
        player.damageMultiplier /= buffMultiplier;
        Debug.Log("攻撃力バフ終了");
    }
}
