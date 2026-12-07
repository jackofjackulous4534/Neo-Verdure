using UnityEngine;

[CreateAssetMenu(fileName = "playerStats", menuName = "Scriptable Objects/playerStats")]
public class playerStats : ScriptableObject
{
    public float MaxHealth;
    public float health;
    public float MaxArmor;
    public float armor;

    public float damage;

    public float speedMulti;
}
