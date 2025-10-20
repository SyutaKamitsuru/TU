using UnityEngine;

// 内側コライダー（inside）用のスクリプト
public class EnemyAoESafeZone : MonoBehaviour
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

    // 内側コライダー（inside）のトリガーイベント
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && parentTrigger != null)
        {
            parentTrigger.AddToSafeZone(other.gameObject);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && parentTrigger != null)
        {
            parentTrigger.RemoveFromSafeZone(other.gameObject);
        }
    }
}