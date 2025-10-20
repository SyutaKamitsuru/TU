using UnityEngine;
using System.Collections.Generic;

public class EnemyAoETrigger : MonoBehaviour
{
    public EnemyAttackData attackData;
    private HashSet<GameObject> playersInRange = new HashSet<GameObject>();

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playersInRange.Add(other.gameObject);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playersInRange.Remove(other.gameObject);
        }
    }

    void OnDestroy()
    {
        foreach (var player in playersInRange)
        {
            Debug.Log($"プレイヤーに{attackData.damage}ダメージ！（AoE消滅時）");
            var playerStatus = player.GetComponent<PlayerStatus>();
            if (playerStatus != null)
            {
                playerStatus.TakeDamage((int)attackData.damage);
            }
        }
    }
}
