using Megastructure.AttributeSystem.Authoring;
using Megastructure.AttributeSystem.Components;
using UnityEngine;

namespace Megastructure.AbilitySystem.Authoring.ModifierMagnitude {
    
    [CreateAssetMenu(menuName = "Gameplay Ability System/Modifier Magnitude/Scaled Attribute Backed")]
    public class ScaledAttributeBackedModifierMagnitude : AttributeBackedModifierMagnitude {
        
        [SerializeField]
        protected AttributeScriptableObject ScalarAttribute;
        
        public override void Initialise(GameplayEffectSpec spec)
        {
            spec.Source.AttributeSystem.GetAttributeValue(BaseValueAttribute, out var sourceAttributeValue);
            spec.SourceCapturedAttribute = sourceAttributeValue;
            
            spec.Source.AttributeSystem.GetAttributeValue(ScalarAttribute, out var scalarAttributeValue);
            spec.SourceCapturedScalarAttribute = scalarAttributeValue;
        }

        private AttributeValue? GetCapturedScalarAttribute(GameplayEffectSpec spec, ECaptureAttributeFrom captureAttributeFrom, 
            ECaptureAttributeWhen captureAttributeWhen, AttributeScriptableObject attributeToCapture)
        {
            if (captureAttributeWhen == ECaptureAttributeWhen.OnCreation && captureAttributeFrom == ECaptureAttributeFrom.Source) {
                // var attributeName = spec.SourceCapturedAttribute.Value.Attribute.name;
                // Debug.Log($"Returning attribute value for attribute {attributeName} : {spec.SourceCapturedAttribute.Value.CurrentValue}");
                return spec.SourceCapturedScalarAttribute;
            }

            switch (captureAttributeFrom)
            {
                case ECaptureAttributeFrom.Source:
                    spec.Source.AttributeSystem.GetAttributeValue(attributeToCapture, out var sourceAttributeValue);
                    return sourceAttributeValue;
                case ECaptureAttributeFrom.Target:
                    spec.Target.AttributeSystem.GetAttributeValue(attributeToCapture, out var targetAttributeValue);
                    return targetAttributeValue;
                default:
                    return null;
            }
        }
        
        /*
         * just capture the base attribute and scalar attribute and multiply them together
         */
        public override float? CalculateMagnitude(GameplayEffectSpec spec) {
            var baseAttributeValue =
                GetCapturedAttribute(spec, CaptureAttributeFrom, CaptureAttributeWhen, BaseValueAttribute);
            
            var scalarAttributeValue =
                GetCapturedScalarAttribute(spec, CaptureAttributeFrom, CaptureAttributeWhen, ScalarAttribute);

            return baseAttributeValue.GetValueOrDefault().CurrentValue *
                   scalarAttributeValue.GetValueOrDefault().CurrentValue;
        }
    }
}