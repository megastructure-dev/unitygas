using System.Collections.Generic;
using Megastructure.AttributeSystem.Authoring;
using Megastructure.AttributeSystem.Components;
using UnityEngine;

namespace Megastructure.AbilitySystem.Samples.AttributesAndEffects {
    [CreateAssetMenu(menuName = "SampleScene/GAS/Attribute Change Handlers/Clamping Handler")]
    public class ClampingHandler : AbstractAttributeEventHandler {
        [SerializeField] private AttributeScriptableObject attribute;
        [SerializeField] private AttributeScriptableObject maxAttribute;
        [SerializeField] private float minValue = 0f;

        public override void PreAttributeChange(
            AttributeSystemComponent attributeSystem,
            List<AttributeValue> prevAttributeValues,
            ref List<AttributeValue> currentAttributeValues) {
            
            if (!TryGetChange(attribute, attributeSystem, prevAttributeValues, currentAttributeValues, out AttributeChange change))
                return;
            if (!TryGetChange(maxAttribute, attributeSystem, prevAttributeValues, currentAttributeValues, out AttributeChange maxChange))
                return;

            AttributeValue current = change.Current;
            AttributeValue max = maxChange.Current;
            bool modified = false;

            if (current.CurrentValue < minValue) { current.CurrentValue = minValue; modified = true; }
            if (current.BaseValue < minValue) { current.BaseValue = minValue; modified = true; }
            if (current.CurrentValue > max.CurrentValue) { current.CurrentValue = max.CurrentValue; modified = true; }
            if (current.BaseValue > max.BaseValue) { current.BaseValue = max.BaseValue; modified = true; }

            if (modified) {
                currentAttributeValues[change.Index] = current;
            }
        }
    }
}