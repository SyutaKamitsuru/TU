using UnityEngine; 

[CreateAssetMenu(menuName = "Skills/WeaponSkill/Physical")]
public class PhysicalSkill : WeaponSkill
{
    public Effect[] effects;
    public int damage;

    public override void Activate(GameObject user, GameObject target)
    {
        if (target.TryGetComponent(out EnemyStatus enemy))
        {
            enemy.TakeDamage(damage);
            Debug.Log($"{skillName} 発動！（物理WS）");
        }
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
