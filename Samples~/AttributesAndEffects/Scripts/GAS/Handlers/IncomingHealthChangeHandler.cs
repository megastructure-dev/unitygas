using System.Collections.Generic;
using Megastructure.AttributeSystem.Authoring;
using Megastructure.AttributeSystem.Components;
using UnityEngine;

namespace Megastructure.AbilitySystem.Samples.AttributesAndEffects {
    [CreateAssetMenu(menuName = "SampleScene/GAS/Attribute Change Handlers/Incoming Health Change Handler")]
    public class IncomingHealthChangeHandler : AbstractAttributeEventHandler {
        [SerializeField] private AttributeScriptableObject incomingAttribute;
        [SerializeField] private AttributeScriptableObject scalarAttribute;
        [SerializeField] private AttributeScriptableObject healthAttribute;
        [SerializeField] private HealthChangeType changeType;

        public override void PreAttributeChange(
            AttributeSystemComponent attributeSystem,
            List<AttributeValue> prevAttributeValues,
            ref List<AttributeValue> currentAttributeValues) {
            if (!TryGetChange(incomingAttribute, attributeSystem, prevAttributeValues, currentAttributeValues, out AttributeChange incoming))
                return;

            if (incoming.Current.CurrentValue == 0 || !incoming.HasChanged) return;

            float scalar = attributeSystem.GetCurrentValue(scalarAttribute, 1f);
            float health = attributeSystem.GetCurrentValue(healthAttribute);
            float scaledAmount = incoming.Current.CurrentValue * scalar;

            float newHealth = changeType == HealthChangeType.DAMAGE
                ? health - scaledAmount
                : health + scaledAmount;

            attributeSystem.SetAttributeBaseValue(healthAttribute, newHealth);
            attributeSystem.SetAttributeBaseValue(incomingAttribute, 0f);
        }

        private enum HealthChangeType {
            DAMAGE,
            HEALING
        }
    }
}