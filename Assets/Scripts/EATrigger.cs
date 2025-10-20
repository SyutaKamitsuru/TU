using UnityEngine;
using System.Collections.Generic;

public class EATrigger : MonoBehaviour
{
    public EnemyAttackData attackData;
    private HashSet<GameObject> playersInRange = new HashSet<GameObject>();

    void Start()
    {
        // 初期化時のデバッグ
        if (attackData == null)
        {
            Debug.LogWarning($"EATrigger {gameObject.name}: EnemyAttackDataが設定されていません。Inspectorで設定してください。");
        }
        else
        {
            Debug.Log($"EATrigger {gameObject.name}: EnemyAttackDataが正常に設定されました。ダメージ: {attackData.damage}");
        }
    }

    public void AddPlayer(GameObject player)
    {
        playersInRange.Add(player);
        Debug.Log($"プレイヤーが範囲内に追加: {player.name}");
    }

    public void RemovePlayer(GameObject player)
    {
        playersInRange.Remove(player);
        Debug.Log($"プレイヤーが範囲外に移動: {player.name}");
    }

    void OnDestroy()
    {
        // attackDataのnullチェック
        if (attackData == null)
        {
            Debug.LogError($"EATrigger {gameObject.name}: EnemyAttackDataがnullのため、ダメージ処理をスキップします。");
            return;
        }

        foreach (var player in playersInRange)
        {
            if (player == null) continue;

            var playerStatus = player.GetComponent<PlayerStatus>();
            if (playerStatus != null)
            {
                Debug.Log($"プレイヤー{player.name}に{attackData.damage}ダメージ！（AoE消滅時）");
                playerStatus.TakeDamage((int)attackData.damage);
            }
            else
            {
                Debug.LogWarning($"プレイヤー{player.name}にPlayerStatusコンポーネントが見つかりません。");
            }
        }
    }
}
