using UnityEngine;

[CreateAssetMenu(fileName = "ComboBonusEffect", menuName = "Scriptable Objects/Effect/ComboBonusEffect")]
public class ComboBonusEffect : Effect
{
    public int bonusDamage;
    public Skill[] prerequisiteSkills; // 例: [A, B, C] ならA→B→Cで発動

    public override void Apply(GameObject user, GameObject target)
    {
        var skillManager = user.GetComponent<SkillManager>();
        if (skillManager != null && skillManager.skillHistory.Count >= prerequisiteSkills.Length)
        {
            bool match = true;
            for (int i = 0; i < prerequisiteSkills.Length; i++)
            {
                int historyIndex = skillManager.skillHistory.Count - prerequisiteSkills.Length + i;
                if (skillManager.skillHistory[historyIndex] != prerequisiteSkills[i])
                {
                    match = false;
                    break;
                }
            }
            if (match)
            {
                if (target.TryGetComponent(out EnemyStatus enemy))
                {
                    enemy.TakeDamage(bonusDamage);
                    Debug.Log($"コンボボーナス発動！{bonusDamage}ダメージ");
                }
            }
        }
        else
        {
            Debug.Log("前提技が成立していないため、コンボボーナスは発動しません。");
        }
    }
}
