using UnityEngine;

namespace Arcane.Combat.Actions
{
    /// <summary>
    /// Data-driven action definition stored as a ScriptableObject asset.
    /// New actions are created as .asset files — no code changes required.
    /// </summary>
    [CreateAssetMenu(menuName = "Arcane/Combat/ActionData", fileName = "NewAction")]
    public class ActionData : ScriptableObject
    {
        [Header("Identity")]
        public string ActionId;
        public string DisplayName;
        [TextArea] public string Description;

        [Header("Cost & Speed")]
        [Range(0, 100)] public float EnergyCost;
        [Range(1, 10)]  public int   SpeedTier;   // lower = faster; resolves first when tied

        [Header("Damage")]
        public float BaseDamage;
        public DamageType DamageType;

        [Header("Counters")]
        [Tooltip("ActionIds this action beats in the resolver.")]
        public string[] CounterIds;

        [Header("Read & Momentum")]
        public float ReadMeterGain;
        public float MomentumShift;
        public float PressureApplied;

        [Header("Cooldown")]
        public float CooldownSeconds;

        [Header("Presentation")]
        public string AnimationTrigger;
        public GameObject FXPrefab;
        public AudioClip  SFX;
    }

    public enum DamageType
    {
        Physical,
        Arcane,
        Void,
        Lightning,
        True          // ignores resistance
    }
}
