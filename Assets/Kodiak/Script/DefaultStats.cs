using UnityEngine;

[CreateAssetMenu(fileName = "DefaultStats", menuName = "Scriptable Objects/DefaultStats")]
public class DefaultStats : ScriptableObject
{
    public float MaxHealth;
    public float health;
    public float MaxArmor;
    public float armor;

    public float damage;

    public float speedMulti;
}
