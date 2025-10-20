using UnityEngine;

[CreateAssetMenu(fileName = "Effect", menuName = "Effect")]
public abstract class Effect : ScriptableObject
{
    public string effectName;

    public abstract void Apply(GameObject user, GameObject target);
}