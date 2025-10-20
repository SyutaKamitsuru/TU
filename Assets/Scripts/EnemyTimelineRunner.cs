using System.Collections;
using UnityEngine;

public class EnemyTimelineRunner : MonoBehaviour
{
    public AttackTimelineData normalTimeline;
    public AttackTimelineData lowHpTimeline;
    public EnemyAttackController attackController;
    public EnemyThreatManager threatManager;
    public EnemyStatus enemyStatus;

    private Coroutine timelineCoroutine;

    void Update()
    {
        if (timelineCoroutine == null && threatManager.HasThreat())
        {
            timelineCoroutine = StartCoroutine(TimelineLoop());
        }
    }

    private IEnumerator TimelineLoop()
    {
        while (enemyStatus.currentHP > 0)
        {
            AttackTimelineData currentTimeline = GetCurrentTimeline();

            yield return StartCoroutine(PlayTimeline(currentTimeline));
        }
    }

    private AttackTimelineData GetCurrentTimeline()
    {
        float hpPercent = (float)enemyStatus.currentHP / enemyStatus.maxHP;

        if (hpPercent <= 0.2f && lowHpTimeline != null)
            return lowHpTimeline;
        else
            return normalTimeline;
    }

    private IEnumerator PlayTimeline(AttackTimelineData timelineData)
    {
        Debug.Log("タイムライン開始");

        foreach (var entry in timelineData.timeline)
        {
            yield return new WaitForSeconds(entry.time);

            if (entry.attackGroup != null && entry.attackGroup.groupEntries != null)
            {
                foreach (var groupEntry in entry.attackGroup.groupEntries)
                {
                    StartCoroutine(ExecuteGroupEntryWithDelay(groupEntry));
                }
            }
        }

        Debug.Log("タイムライン終了");
    }

    private IEnumerator ExecuteGroupEntryWithDelay(AttackTimelineData.AttackGroupEntry groupEntry)
    {
        yield return new WaitForSeconds(groupEntry.delay);

        Transform spawnPoint = null;
        if (!string.IsNullOrEmpty(groupEntry.aoeSpawnPointName))
        {
            var obj = GameObject.Find(groupEntry.aoeSpawnPointName);
            if (obj != null) spawnPoint = obj.transform;
        }

        attackController.ExecuteAttack(groupEntry.attack, spawnPoint);
    }
}
