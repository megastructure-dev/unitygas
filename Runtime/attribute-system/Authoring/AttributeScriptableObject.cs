using System.Collections.Generic;
using Megastructure.AttributeSystem.Components;
using UnityEngine;

namespace Megastructure.AttributeSystem.Authoring {
    /// <summary>
    /// This asset defines a single player attribute
    /// </summary>
    [CreateAssetMenu(menuName = "Gameplay Ability System/Attribute/Base Attribute")]
    public class AttributeScriptableObject : ScriptableObject {
        public virtual AttributeValue CalculateCurrentAttributeValue(AttributeValue attributeValue, List<AttributeValue> otherAttributeValues) {
            attributeValue.CurrentValue = (attributeValue.BaseValue + attributeValue.Modifier.Add) * (attributeValue.Modifier.Multiply + 1);

            if (attributeValue.Modifier.Override != 0) {
                attributeValue.CurrentValue = attributeValue.Modifier.Override;
            }
            
            return attributeValue;
        }
    }
}
