using Arcane.Core.Events;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Arcane.UI.HUD
{
    /// <summary>
    /// Reads GameEvents and updates the in-match HUD.
    /// The HUD never calls into combat systems directly;
    /// it is purely a display layer.
    /// </summary>
    public class CombatHUD : MonoBehaviour
    {
        [Header("Player A")]
        [SerializeField] private Slider     _readMeterA;
        [SerializeField] private Slider     _momentumBarA;
        [SerializeField] private Slider     _energyBarA;
        [SerializeField] private Slider     _pressureBarA;
        [SerializeField] private TextMeshProUGUI _healthTextA;

        [Header("Player B")]
        [SerializeField] private Slider     _readMeterB;
        [SerializeField] private Slider     _momentumBarB;
        [SerializeField] private Slider     _energyBarB;
        [SerializeField] private Slider     _pressureBarB;
        [SerializeField] private TextMeshProUGUI _healthTextB;

        [Header("Round Info")]
        [SerializeField] private TextMeshProUGUI _roundLabel;

        private string _playerAId;
        private string _playerBId;

        public void Initialise(string playerAId, string playerBId)
        {
            _playerAId = playerAId;
            _playerBId = playerBId;

            GameEvents.Subscribe<ReadMeterChangedEvent>(OnReadMeterChanged);
            GameEvents.Subscribe<MomentumChangedEvent>(OnMomentumChanged);
            GameEvents.Subscribe<EnergyChangedEvent>(OnEnergyChanged);
            GameEvents.Subscribe<PressureChangedEvent>(OnPressureChanged);
            GameEvents.Subscribe<RoundStartedEvent>(OnRoundStarted);
        }

        private void OnDestroy()
        {
            GameEvents.Unsubscribe<ReadMeterChangedEvent>(OnReadMeterChanged);
            GameEvents.Unsubscribe<MomentumChangedEvent>(OnMomentumChanged);
            GameEvents.Unsubscribe<EnergyChangedEvent>(OnEnergyChanged);
            GameEvents.Unsubscribe<PressureChangedEvent>(OnPressureChanged);
            GameEvents.Unsubscribe<RoundStartedEvent>(OnRoundStarted);
        }

        // ── Event handlers ─────────────────────────────────────────────────────

        private void OnReadMeterChanged(ReadMeterChangedEvent evt)
        {
            var bar = evt.PlayerId == _playerAId ? _readMeterA : _readMeterB;
            if (bar) bar.value = evt.NewValue / 100f;
        }

        private void OnMomentumChanged(MomentumChangedEvent evt)
        {
            var bar = evt.PlayerId == _playerAId ? _momentumBarA : _momentumBarB;
            if (bar) bar.value = (evt.NewValue + 100f) / 200f;  // -100..100 → 0..1
        }

        private void OnEnergyChanged(EnergyChangedEvent evt)
        {
            var bar = evt.PlayerId == _playerAId ? _energyBarA : _energyBarB;
            if (bar) bar.value = evt.NewValue / Combat.Energy.EnergySystem.MaxEnergy;
        }

        private void OnPressureChanged(PressureChangedEvent evt)
        {
            var bar = evt.PlayerId == _playerAId ? _pressureBarA : _pressureBarB;
            if (bar) bar.value = evt.NewValue / Combat.Pressure.PressureSystem.MaxPressure;
        }

        private void OnRoundStarted(RoundStartedEvent evt)
        {
            if (_roundLabel) _roundLabel.text = $"Round {evt.RoundNumber}";
        }
    }
}
