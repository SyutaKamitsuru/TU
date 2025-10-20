using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TargetController : MonoBehaviour
{
    public float targetRange = 20f;
    private List<EnemyStatus> enemiesInRange = new List<EnemyStatus>();
    private int currentTargetIndex = -1;
    private EnemyStatus currentTarget;

    public EnemyStatus CurrentTarget
    {
        get { return currentTarget; }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            UpdateEnemiesInRange();
            CycleTarget();
        }
    }

    // 範囲内の敵を距離が近い順に取得
    void UpdateEnemiesInRange()
    {
        enemiesInRange = FindObjectsByType<EnemyStatus>(FindObjectsSortMode.None)
            .Where(e => Vector3.Distance(transform.position, e.transform.position) <= targetRange)
            .OrderBy(e => Vector3.Distance(transform.position, e.transform.position))
            .ToList();
    }

    // ターゲットを順送り
    void CycleTarget()
    {
        // 前のターゲットの表示を消す
        if (currentTarget != null)
        {
            currentTarget.SetTargeted(false);
        }

        currentTargetIndex++;

        if (currentTargetIndex >= enemiesInRange.Count)
        {
            // すべての敵を巡回し終わったらターゲット解除
            currentTarget = null;
            currentTargetIndex = -1;
            Debug.Log("ターゲット解除");
        }
        else
        {
            currentTarget = enemiesInRange[currentTargetIndex];
            currentTarget.SetTargeted(true);
            Debug.Log("ターゲット: " + currentTarget.name);
        }
    }
}
