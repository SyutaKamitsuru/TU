using UnityEngine;
using System.Collections.Generic;

public class SkillManager : MonoBehaviour
{
    public Skill[] skills;
    private float[] nextAvailableTimes;
    public TargetController targetController;
    public List<Skill> skillHistory = new List<Skill>();
    public int maxHistory = 10; // Listによるスキル履歴の保持数


    void Start()
    {
        nextAvailableTimes = new float[skills.Length];
    }

    void Update()
    {
        for (int i = 0; i < skills.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) && targetController.CurrentTarget != null)
            {
                TryActivateSkill(i, targetController.CurrentTarget.gameObject);
            }
        }

        // Qキーでターゲットとの距離を表示
        if (Input.GetKeyDown(KeyCode.Q) && targetController.CurrentTarget != null)
        {
            float distance = Vector3.Distance(transform.position, targetController.CurrentTarget.transform.position);
            Debug.Log($"ターゲットまでの距離: {distance:F2} 単位");
        }
    }

    void TryActivateSkill(int index, GameObject target)
    {
        if (skills == null || index < 0 || index >= skills.Length) return;

        // AbilityかつneedTarget==falseの場合はターゲット不要
        bool requiresTarget = true;
        if (skills[index] is Ability ability)
        {
            requiresTarget = ability.needTarget;
        }

        if (requiresTarget && target == null)
        {
            Debug.Log($"{skills[index].skillName} はターゲットが必要です");
            return;
        }

        // 距離チェック（ターゲットが必要な場合のみ）
        if (requiresTarget && !IsTargetInRange(skills[index], target))
        {
            Debug.Log($"{skills[index].skillName} はターゲットが範囲外です");
            return;
        }

        if (Time.time >= nextAvailableTimes[index])
        {
            skills[index].Activate(gameObject, target);
            RegisterSkill(skills[index]);
            nextAvailableTimes[index] = Time.time + skills[index].cooldown;
            Debug.Log($"{skills[index].skillName} 使用！（クールダウン開始）");

            // ここでnextSkillを表示
            /*
            if (skills[index].nextSkills != null && skills[index].nextSkills.Length > 0)
            {
                foreach (var next in skills[index].nextSkills)
                {
                    if (next != null)
                        Debug.Log($"このスキルのnextSkill候補: 「{next.skillName}」");
                }
            }
            else
            {
                Debug.Log("このスキルにnextSkillは設定されていません");
            }
            */
        }
        else
        {
            float remaining = nextAvailableTimes[index] - Time.time;
            Debug.Log($"{skills[index].skillName} はあと {remaining:F1} 秒で再使用可能");
        }
    }

    bool IsTargetInRange(Skill skill, GameObject target)
    {
        // WeaponSkillの場合のみRangeチェックを行う
        if (skill is WeaponSkill weaponSkill)
        {
            // Rangeが0以下の場合は距離に関係なく発動
            if (weaponSkill.Range <= 0)
            {
                return true;
            }

            float distance = Vector3.Distance(transform.position, target.transform.position);
            return distance <= weaponSkill.Range;
        }

        // WeaponSkill以外のスキルは距離に関係なく発動
        return true;
    }

    //スキル履歴の保持
    public void RegisterSkill(Skill skill) {
        skillHistory.Add(skill);
        if (skillHistory.Count > maxHistory)
            skillHistory.RemoveAt(0);
    }

    
}
