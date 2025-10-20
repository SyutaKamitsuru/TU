using UnityEngine;

[CreateAssetMenu(menuName = "Skills/WeaponSkill/Magic")]
public class MagicSkill : WeaponSkill
{
    public int damage;
    public float castTime;

    public override void Activate(GameObject user, GameObject target)
    {
        Debug.Log($"{skillName} 詠唱開始（{castTime}秒）");

        // 詠唱完了後に実際のダメージ処理を行うイメージ
    }
}
