using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Ability")]
public class Ability : Skill
{
    public Effect[] effects;

    public bool needTarget = true;

    public override void Activate(GameObject user, GameObject target)
    {
        Debug.Log($"{skillName} 発動！（アビリティ）");

        if (effects == null || effects.Length == 0) return;

        foreach (Effect effect in effects)
        {
            if (effect != null)
            {
                effect.Apply(user, target);
            }
        }
    }
}
