using System.Linq;
using Arcane.Core.Events;

namespace Arcane.Combat.Prediction
{
    /// <summary>
    /// Heart of ARCANE's combat.
    ///
    /// The Prediction Engine receives both players' chosen ActionData IDs and
    /// determines the outcome purely from data — no game-object references,
    /// no scene coupling.  The Animation System then visualises the result.
    ///
    /// Rebalancing is done by editing ActionData assets, not this class.
    /// </summary>
    public class PredictionEngine
    {
        private readonly ActionRegistry _registry;

        public PredictionEngine(ActionRegistry registry)
        {
            _registry = registry;
        }

        /// <summary>
        /// Resolve both players' choices and publish the result as an event.
        /// </summary>
        public ResolutionResult Resolve(
            string attackerId, string attackerActionId,
            string defenderId, string defenderActionId)
        {
            var aAction = _registry.Get(attackerActionId);
            var dAction = _registry.Get(defenderActionId);

            var outcome = DetermineOutcome(aAction, dAction);

            float damage = outcome == ResolutionOutcome.AttackerWins
                ? aAction.BaseDamage
                : outcome == ResolutionOutcome.DefenderWins
                    ? dAction.BaseDamage
                    : 0f;

            string winnerId = outcome switch
            {
                ResolutionOutcome.AttackerWins => attackerId,
                ResolutionOutcome.DefenderWins => defenderId,
                _                              => null
            };

            var result = new ResolutionResult
            {
                AttackerId  = attackerId,
                DefenderId  = defenderId,
                Outcome     = outcome,
                DamageDealt = damage,
                WinnerId    = winnerId
            };

            GameEvents.Publish(new ActionsResolvedEvent
            {
                AttackerId  = attackerId,
                DefenderId  = defenderId,
                Outcome     = outcome,
                DamageDealt = damage
            });

            return result;
        }

        private ResolutionOutcome DetermineOutcome(
            Actions.ActionData aAction,
            Actions.ActionData dAction)
        {
            bool attackerCounters = aAction.CounterIds != null &&
                                    aAction.CounterIds.Contains(dAction.ActionId);

            bool defenderCounters = dAction.CounterIds != null &&
                                    dAction.CounterIds.Contains(aAction.ActionId);

            if (attackerCounters && defenderCounters)
                return ResolutionOutcome.Clash;

            if (attackerCounters)
                return ResolutionOutcome.AttackerWins;

            if (defenderCounters)
                return ResolutionOutcome.DefenderWins;

            // Neither counters the other — resolve by speed tier (lower = faster)
            if (aAction.SpeedTier < dAction.SpeedTier)
                return ResolutionOutcome.AttackerWins;

            if (dAction.SpeedTier < aAction.SpeedTier)
                return ResolutionOutcome.DefenderWins;

            return ResolutionOutcome.Neutral;
        }
    }

    public struct ResolutionResult
    {
        public string             AttackerId;
        public string             DefenderId;
        public ResolutionOutcome  Outcome;
        public float              DamageDealt;
        public string             WinnerId;     // null on Clash / Neutral
    }
}
