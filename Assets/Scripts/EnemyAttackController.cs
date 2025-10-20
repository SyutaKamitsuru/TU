using UnityEngine;
using System.Collections;

public class EnemyAttackController : MonoBehaviour
{
    public EnemyAttackData[] attacks;
    public Transform attackOrigin;

    private float[] cooldownTimers;

    private EnemyThreatManager threatManager;

    void Start()
    {
        cooldownTimers = new float[attacks.Length];
        threatManager = GetComponent<EnemyThreatManager>();
    }

    void Update()
    {
        for (int i = 0; i < cooldownTimers.Length; i++)
        {
            if (cooldownTimers[i] > 0)
                cooldownTimers[i] -= Time.deltaTime;
        }

        // テスト用にキーで攻撃
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            TryAttack(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            TryAttack(1);
        }
    }

    void TryAttack(int index)
    {
        if (index < 0 || index >= attacks.Length) return;

        if (cooldownTimers[index] <= 0)
        {
            ExecuteAttack(attacks[index]);
            cooldownTimers[index] = attacks[index].cooldown;
        }
    }

    public void ExecuteAttack(EnemyAttackData attack, Transform aoeSpawnPoint = null)
    {
        Debug.Log($"攻撃: {attack.attackName}");

        if (attack.isAoE)
        {
            StartCoroutine(SpawnAoEWithDelay(attack, aoeSpawnPoint));
        }
        else
        {
            GameObject target = threatManager.GetHighestThreatPlayer();
            if (target != null)
            {
                var playerStatus = target.GetComponent<PlayerStatus>();
                if (playerStatus != null)
                {
                    playerStatus.TakeDamage((int)attack.damage);
                    threatManager.AddThreat(target, attack.damage);
                    Debug.Log($"{target.name} に単体攻撃で {attack.damage} ダメージ");
                }
            }
            else
            {
                Debug.Log("攻撃対象がいません（敵視リスト空）");
            }
        }
    }

    private IEnumerator SpawnAoEWithDelay(EnemyAttackData attack, Transform aoeSpawnPoint)
    {
        yield return new WaitForSeconds(attack.aoeDelay);

        GameObject aoe = null;
        Quaternion rotation = Quaternion.Euler(0, attack.aoeAngleY, 0);
        Vector3 spawnPos = (aoeSpawnPoint != null) ? aoeSpawnPoint.position : attackOrigin.position;
        Debug.Log($"AoE生成位置: {spawnPos} (参照: {(aoeSpawnPoint != null ? aoeSpawnPoint.name : attackOrigin.name)})");

        switch (attack.aoeType)
        {
            case AoEType.Circle_s:
            case AoEType.Circle_m:
            case AoEType.Circle_l:
            case AoEType.Donut:
                aoe = Instantiate(attack.aoePrefab, spawnPos, rotation);
                aoe.transform.localScale = attack.aoeSize;
                break;

            case AoEType.Harlf_circle:
            case AoEType.Fan30:
            case AoEType.Fan90:
                aoe = Instantiate(attack.aoePrefab, spawnPos, rotation * attackOrigin.rotation);
                aoe.transform.localScale = attack.aoeSize;
                break;

            default:
                aoe = Instantiate(attack.aoePrefab, spawnPos, rotation);
                aoe.transform.localScale = attack.aoeSize;
                break;
        }

        if (aoe != null)
        {
            if (attack.aoeType == AoEType.Donut)
            {
                var trigger = aoe.GetComponent<EnemyAoETriggerExcept>();
                if (trigger != null)
                {
                    trigger.attackData = attack;
                    Debug.Log("[EnemyAttackController] Donut: attackDataセット完了");
                }
                else
                {
                    Debug.LogWarning("[EnemyAttackController] Donut: EnemyAoETriggerExceptが見つかりません");
                }
            }
            else
            {
                var trigger = aoe.GetComponent<EnemyAoETrigger>();
                if (trigger != null)
                {
                    trigger.attackData = attack;
                }
                else
                {
                    // EATrigger対応
                    var eaTrigger = aoe.GetComponent<EATrigger>();
                    if (eaTrigger != null)
                    {
                        eaTrigger.attackData = attack;
                        Debug.Log("[EnemyAttackController] Fan30: EATriggerにattackDataセット完了");
                    }
                    else
                    {
                        Debug.LogWarning("[EnemyAttackController] Fan30: EATriggerが見つかりません");
                    }
                }
            }

            Destroy(aoe, attack.aoeDuration);
        }
    }
}
