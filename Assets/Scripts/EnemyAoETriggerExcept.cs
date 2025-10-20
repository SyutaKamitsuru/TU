using UnityEngine;
using System.Collections.Generic;

public class EnemyAoETriggerExcept : MonoBehaviour
{
    public EnemyAttackData attackData;
    private HashSet<GameObject> playersInRange = new HashSet<GameObject>();
    private HashSet<GameObject> playersInSafeZone = new HashSet<GameObject>();
    private int cachedDamage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        if (attackData != null)
            cachedDamage = (int)attackData.damage;
        
        // 初期化
        playersInRange.Clear();
        playersInSafeZone.Clear();
    }

    void OnDisable()
    {
        // 外側コライダーに接触しているが、内側コライダーに接触していないプレイヤーにダメージ
        foreach (var player in playersInRange)
        {
            if (player == null) continue;
            
            // 内側コライダーに接触していない場合のみダメージ
            if (!playersInSafeZone.Contains(player))
            {
                Debug.Log($"プレイヤーに{attackData.damage}ダメージ！（AoE消滅時/外側のみ接触）");
                var playerStatus = player.GetComponent<PlayerStatus>();
                if (playerStatus != null)
                {
                    playerStatus.TakeDamage((int)attackData.damage);
                }
            }
            else
            {
                Debug.Log($"プレイヤー{player.name}は内側コライダーに接触しているためダメージ無効");
            }
        }
        
        // 多重実行防止
        playersInRange.Clear();
        playersInSafeZone.Clear();
    }

    void OnDestroy()
    {
        // OnDisableと同じ処理
        foreach (var player in playersInRange)
        {
            if (player == null)
            {
                Debug.LogWarning("player is null (OnDestroy)");
                continue;
            }
            if (attackData == null)
            {
                Debug.LogWarning("attackData is null (OnDestroy)");
                continue;
            }
            
            // 内側コライダーに接触していない場合のみダメージ
            if (!playersInSafeZone.Contains(player))
            {
                Debug.Log($"プレイヤーに{attackData.damage}ダメージ！（AoE消滅時/外側のみ接触）");
                var playerStatus = player.GetComponent<PlayerStatus>();
                if (playerStatus == null)
                {
                    Debug.LogWarning($"{player.name} のPlayerStatusがnull (OnDestroy)");
                    continue;
                }
                playerStatus.TakeDamage((int)attackData.damage);
            }
            else
            {
                Debug.Log($"プレイヤー{player.name}は内側コライダーに接触しているためダメージ無効");
            }
        }
    }

    // 内側コライダーからの通知用メソッド
    public void AddToSafeZone(GameObject player)
    {
        playersInSafeZone.Add(player);
        Debug.Log($"内側コライダーに接触（安全地帯）: {player.name}");
    }

    public void RemoveFromSafeZone(GameObject player)
    {
        playersInSafeZone.Remove(player);
        Debug.Log($"内側コライダーから離脱（安全地帯解除）: {player.name}");
    }

    // 外側コライダーからの通知用メソッド
    public void AddToRange(GameObject player)
    {
        playersInRange.Add(player);
        Debug.Log($"外側コライダーに接触: {player.name}");
    }

    public void RemoveFromRange(GameObject player)
    {
        playersInRange.Remove(player);
        Debug.Log($"外側コライダーから離脱: {player.name}");
    }

    // 厳密な重なり判定（必要に応じて使用）
    bool IsColliding(Collider a, Collider b)
    {
        Vector3 direction;
        float distance;
        return Physics.ComputePenetration(
            a, a.transform.position, a.transform.rotation,
            b, b.transform.position, b.transform.rotation,
            out direction, out distance
        );
    }
}
