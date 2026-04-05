using UnityEngine;

[CreateAssetMenu(menuName = "BatteryBreaker/Upgrade")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    [TextArea] public string description;

    public enum UpgradeType { MaxEnergy, FireRate, MoveSpeed, BulletDamage }
    public UpgradeType type;
    public float amount; // The value to add (e.g., +1 energy or +2 speed)
}