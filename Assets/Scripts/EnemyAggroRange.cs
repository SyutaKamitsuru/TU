using UnityEngine;

public class EnemyAggroRange : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var threatManager = GetComponentInParent<EnemyThreatManager>();
            if (threatManager != null)
            {
                threatManager.RegisterPlayer(other.gameObject, 1); // 初期敵視値は1とか
            }
        }
    }
}
