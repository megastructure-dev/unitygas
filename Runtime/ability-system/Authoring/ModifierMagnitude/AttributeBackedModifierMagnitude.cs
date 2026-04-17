using Megastructure.AttributeSystem.Authoring;
using Megastructure.AttributeSystem.Components;
using UnityEngine;

namespace Megastructure.AbilitySystem.Authoring.ModifierMagnitude
{
    [CreateAssetMenu(menuName = "Gameplay Ability System/Modifier Magnitude/Attribute Backed")]
    public class AttributeBackedModifierMagnitude : ModifierMagnitudeScriptableObject {
        public bool useScalingFunction = true;
        
        public AnimationCurve ScalingFunction;

        [SerializeField]
        protected AttributeScriptableObject BaseValueAttribute;

        [SerializeField]
        protected ECaptureAttributeFrom CaptureAttributeFrom;

        [SerializeField]
        protected ECaptureAttributeWhen CaptureAttributeWhen;


        public override void Initialise(GameplayEffectSpec spec)
        {
            spec.Source.AttributeSystem.GetAttributeValue(BaseValueAttribute, out var sourceAttributeValue);
            spec.SourceCapturedAttribute = sourceAttributeValue;
        }

        public override float? CalculateMagnitude(GameplayEffectSpec spec)
        {
            if (useScalingFunction) {
                return ScalingFunction.Evaluate(
                    GetCapturedAttribute(
                        spec, CaptureAttributeFrom, CaptureAttributeWhen, BaseValueAttribute
                    ).GetValueOrDefault().CurrentValue
                );
            }
            
            var result = GetCapturedAttribute(
                    spec, 
                    CaptureAttributeFrom, 
                    CaptureAttributeWhen, 
                    BaseValueAttribute)
                .GetValueOrDefault().CurrentValue;
            
            // Debug.Log($"<color=yellow>Calculated magnitude {result} for " +
            //           $"modifier {name} from attribute {BaseValueAttribute.name}</color>");

            return result;
        }

        protected AttributeValue? GetCapturedAttribute(GameplayEffectSpec spec, ECaptureAttributeFrom captureAttributeFrom, 
            ECaptureAttributeWhen captureAttributeWhen, AttributeScriptableObject attributeToCapture)
        {
            if (captureAttributeWhen == ECaptureAttributeWhen.OnCreation && captureAttributeFrom == ECaptureAttributeFrom.Source) {
                // var attributeName = spec.SourceCapturedAttribute.Value.Attribute.name;
                // Debug.Log($"Returning attribute value for attribute {attributeName} : {spec.SourceCapturedAttribute.Value.CurrentValue}");
                return spec.SourceCapturedAttribute;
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
    }
}
