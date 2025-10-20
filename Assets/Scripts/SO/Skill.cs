using UnityEngine;

public abstract class Skill : ScriptableObject
{
    public string skillName;
    public float cooldown;
    public Sprite icon;

    public Skill[] nextSkills;

    public abstract void Activate(GameObject user, GameObject target);
}
