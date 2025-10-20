using UnityEngine;

// 外側コライダー（outside）用のスクリプト
public class EnemyAoEOuterZone : MonoBehaviour
{
    private EnemyAoETriggerExcept parentTrigger;

    void Start()
    {
        // 親オブジェクトのEnemyAoETriggerExceptを取得
        parentTrigger = GetComponentInParent<EnemyAoETriggerExcept>();
        
        if (parentTrigger == null)
        {
            Debug.LogError("親オブジェクトにEnemyAoETriggerExceptが見つかりません。");
        }
    }

    // 外側コライダー（outside）のトリガーイベント
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && parentTrigger != null)
        {
            parentTrigger.AddToRange(other.gameObject);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && parentTrigger != null)
        {
            parentTrigger.RemoveFromRange(other.gameObject);
        }
    }
} 