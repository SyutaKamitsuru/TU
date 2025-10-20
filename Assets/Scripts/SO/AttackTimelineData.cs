using UnityEngine;

[CreateAssetMenu(fileName = "NewTimeline", menuName = "Enemy/AttackTimeline")]
public class AttackTimelineData : ScriptableObject
{
    [System.Serializable]
    public class AttackGroupEntry
    {
        public EnemyAttackData attack;
        public float delay;
        public string aoeSpawnPointName;
    }

    [System.Serializable]
    public class AttackGroup
    {
        public string groupName; // グループ名
        public AttackGroupEntry[] groupEntries;
    }

    [System.Serializable]
    public class TimelineEntry
    {
        public float time; // 発動タイミング（秒）
        public AttackGroup attackGroup;
    }

    public TimelineEntry[] timeline;
}
