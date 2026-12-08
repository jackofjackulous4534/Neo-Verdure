using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeTracker", menuName = "Scriptable Objects/UpgradeTracker")]
public class UpgradeTracker : ScriptableObject
{
    public int armor;
    public int health;
    public int damage;
    public int speed;
}
