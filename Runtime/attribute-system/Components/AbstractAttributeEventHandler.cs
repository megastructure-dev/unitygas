using System.Collections.Generic;
using Megastructure.AttributeSystem.Authoring;
using UnityEngine;

namespace Megastructure.AttributeSystem.Components {
    public abstract class AbstractAttributeEventHandler : ScriptableObject {
        public abstract void PreAttributeChange(AttributeSystemComponent attributeSystem, 
            List<AttributeValue> prevAttributeValues, ref List<AttributeValue> currentAttributeValues);

        public struct AttributeChange {
            public int Index;
            public AttributeValue Previous;
            public AttributeValue Current;
            
            public float Delta => Current.CurrentValue - Previous.CurrentValue;
            public bool HasChanged => !Mathf.Approximately(Delta, 0f);
        }

        protected bool TryGetChange(
            AttributeScriptableObject attribute, AttributeSystemComponent attributeSystem,
            List<AttributeValue> prevAttributeValues, List<AttributeValue> currentAttributeValues,
            out AttributeChange attributeChange) {
            attributeChange = default;

            if (!attributeSystem.mAttributeIndexCache.TryGetValue(attribute, out int index)) return false;

            attributeChange = new AttributeChange {
                Index = index,
                Previous = prevAttributeValues[index],
                Current = currentAttributeValues[index]
            };

            return true;
        }
    }
}
