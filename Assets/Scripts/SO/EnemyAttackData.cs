using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyAttack", menuName = "Enemy/Attack")]
public class EnemyAttackData : ScriptableObject
{
    public string attackName;
    public float damage;
    public float cooldown;

    [Header("AoE Settings")]
    public bool isAoE = false; // AoE攻撃かどうか
    public AoEType aoeType = AoEType.Circle_s;
    public GameObject aoePrefab; // AoEプレハブ
    public Vector3 aoeSize = new Vector3(3 , 1, 3); // AoE範囲
    public float aoeAngleY = 0f; // AoE生成時のY軸角度
    public float aoeDelay = 0.5f; // 詠唱完了→AoE表示までの待機時間
    public float aoeDuration = 2f; // AoEの表示時間
    public GameObject displayPrefab;   //攻撃の見た目プレハブ
    public float DestroyGrace = 0f;
}

public enum AoEType
{
    Circle_s,

    Circle_m,

    Circle_l,

    Harlf_circle,

    Fan30,

    Fan90,
    Donut
}