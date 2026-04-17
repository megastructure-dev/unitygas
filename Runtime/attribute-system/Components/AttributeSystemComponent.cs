using System;
using System.Collections.Generic;
using System.Linq;
using Megastructure.AttributeSystem.Authoring;
using UnityEngine;

namespace Megastructure.AttributeSystem.Components
{

    /// <summary>
    /// Manages the attributes for a game character
    /// </summary>
    public class AttributeSystemComponent : MonoBehaviour
    {
        [SerializeField]
        private AbstractAttributeEventHandler[] AttributeSystemEvents;

        /// <summary>
        /// Attribute sets assigned to the game character
        /// </summary>
        [SerializeField]
        private List<AttributeScriptableObject> Attributes;

        [SerializeField]
        private List<AttributeValue> AttributeValues;

        [SerializeField] 
        private List<AttributeSetScriptableObject> AttributeSets;

        private bool mAttributeDictStale;
        public Dictionary<AttributeScriptableObject, int> mAttributeIndexCache { get; private set; } = new Dictionary<AttributeScriptableObject, int>();

        /// <summary>
        /// Marks attribute cache dirty, so it can be recreated next time it is required
        /// </summary>
        public void MarkAttributesDirty()
        {
            this.mAttributeDictStale = true;
        }

        public void AddAttributeSystemEvent(AbstractAttributeEventHandler newEventHandler) {
            AttributeSystemEvents = AttributeSystemEvents.Prepend(newEventHandler).ToArray();
        }

        public void RemoveAttributeSystemEvent(AbstractAttributeEventHandler eventHandlerToRemove) {
            var eventList = AttributeSystemEvents.ToList();
            eventList.Remove(eventHandlerToRemove);
            AttributeSystemEvents = eventList.ToArray();
        }

        /// <summary>
        /// Gets the value of an attribute.  Note that the returned value is a copy of the struct, so modifying it
        /// does not modify the original attribute
        /// </summary>
        /// <param name="attribute">Attribute to get value for</param>
        /// <param name="value">Returned attribute</param>
        /// <returns>True if attribute was found, false otherwise.</returns>
        public bool GetAttributeValue(AttributeScriptableObject attribute, out AttributeValue value)
        {
            // If dictionary is stale, rebuild it
            var attributeCache = GetAttributeCache();


            // We use a cache to store the index of the attribute in the list, so we don't
            // have to iterate through it every time
            if (attributeCache.TryGetValue(attribute, out var index))
            {
                value = AttributeValues[index];
                return true;
            }


            // No matching attribute found
            value = new AttributeValue();
            return false;
        }

        public void SetAttributeBaseValue(AttributeScriptableObject attribute, float value)
        {
            // If dictionary is stale, rebuild it
            var attributeCache = GetAttributeCache();
            if (!attributeCache.TryGetValue(attribute, out var index)) return;
            var attributeValue = AttributeValues[index];
            attributeValue.BaseValue = value;
            AttributeValues[index] = attributeValue;
        }

        /// <summary>
        /// Sets value of an attribute.  Note that the out value is a copy of the struct, so modifying it
        /// does not modify the original attribute
        /// </summary>
        /// <param name="attribute">Attribute to set</param>
        /// <param name="modifierType">How to modify the attribute</param>
        /// <param name="value">Copy of newly modified attribute</param>
        /// <returns>True, if attribute was found.</returns>
        public bool UpdateAttributeModifiers(AttributeScriptableObject attribute, AttributeModifier modifier, out AttributeValue value)
        {
            // If dictionary is stale, rebuild it
            var attributeCache = GetAttributeCache();

            // We use a cache to store the index of the attribute in the list, so we don't
            // have to iterate through it every time
            if (attributeCache.TryGetValue(attribute, out var index))
            {
                // Get a copy of the attribute value struct
                value = AttributeValues[index];
                value.Modifier = value.Modifier.Combine(modifier);

                // Structs are copied by value, so the modified attribute needs to be reassigned to the array
                AttributeValues[index] = value;
                return true;
            }

            // No matching attribute found
            value = new AttributeValue();
            return false;
        }

        /// <summary>
        /// Add attributes to this attribute system.  Duplicates are ignored.
        /// </summary>
        /// <param name="attributes">Attributes to add</param>
        public void AddAttributes(params AttributeScriptableObject[] attributes)
        {
            // If this attribute already exists, we don't need to add it.  For that, we need to make sure the cache is up to date.
            var attributeCache = GetAttributeCache();

            for (var i = 0; i < attributes.Length; i++)
            {
                if (attributeCache.ContainsKey(attributes[i]))
                {
                    continue;
                }

                this.Attributes.Add(attributes[i]);
                attributeCache.Add(attributes[i], this.Attributes.Count - 1);
            }
        }

        /// <summary>
        /// Remove attributes from this attribute system.
        /// </summary>
        /// <param name="attributes">Attributes to remove</param>
        public void RemoveAttributes(params AttributeScriptableObject[] attributes)
        {
            for (var i = 0; i < attributes.Length; i++)
            {
                this.Attributes.Remove(attributes[i]);
            }

            // Update attribute cache
            GetAttributeCache();
        }

        public void ResetAll()
        {
            for (var i = 0; i < this.AttributeValues.Count; i++)
            {
                var defaultAttribute = new AttributeValue();
                defaultAttribute.Attribute = this.AttributeValues[i].Attribute;
                this.AttributeValues[i] = defaultAttribute;
            }
        }

        public void ResetAttributeModifiers()
        {
            for (var i = 0; i < this.AttributeValues.Count; i++)
            {
                var attributeValue = this.AttributeValues[i];
                attributeValue.Modifier = default;
                this.AttributeValues[i] = attributeValue;
            }
        }

        private void InitialiseAttributeValues()
        {
            // basic AttributeSet support - just add the Attributes from the 
            // set (if provided) to the Attribute list
            if (AttributeSets != null) {
                foreach (var set in AttributeSets) {
                    Attributes.AddRange(set.Attributes);
                }
            }
            
            for (var i = 0; i < Attributes.Count; i++)
            {
                this.AttributeValues.Add(new AttributeValue()
                {
                    Attribute = this.Attributes[i],
                    Modifier = new AttributeModifier()
                    {
                        Add = 0f,
                        Multiply = 0f,
                        Override = 0f
                    }
                }
                );
            }
        }

        private List<AttributeValue> prevAttributeValues = new List<AttributeValue>();
        public void UpdateAttributeCurrentValues()
        {
            prevAttributeValues.Clear();
            for (var i = 0; i < this.AttributeValues.Count; i++)
            {
                var _attribute = this.AttributeValues[i];
                prevAttributeValues.Add(_attribute);
                this.AttributeValues[i] = _attribute.Attribute.CalculateCurrentAttributeValue(_attribute, this.AttributeValues);
            }

            foreach (var attrEvent in AttributeSystemEvents) {
                if (attrEvent == null) {
                    Debug.Log($"Attribute Event Handler is null on object {gameObject.name}");
                    continue;
                }
                attrEvent.PreAttributeChange(this, prevAttributeValues, ref this.AttributeValues);
            }
        }

        private Dictionary<AttributeScriptableObject, int> GetAttributeCache()
        {
            if (mAttributeDictStale)
            {
                mAttributeIndexCache.Clear();
                for (var i = 0; i < AttributeValues.Count; i++)
                {
                    mAttributeIndexCache.Add(AttributeValues[i].Attribute, i);
                }
                this.mAttributeDictStale = false;
            }
            return mAttributeIndexCache;
        }

        private void Awake()
        {
            InitialiseAttributeValues();
            this.MarkAttributesDirty();
            GetAttributeCache();
        }

        private void LateUpdate()
        {
            UpdateAttributeCurrentValues();
        }

        public float GetCurrentValue(AttributeScriptableObject attribute, float fallback = Single.NaN) {
            return GetAttributeValue(attribute, out var value) ? value.CurrentValue : fallback;
        }
        
        public float GetBaseValue(AttributeScriptableObject attribute, float fallback = Single.NaN) {
            return GetAttributeValue(attribute, out var value) ? value.BaseValue : fallback;
        }
    }
}
