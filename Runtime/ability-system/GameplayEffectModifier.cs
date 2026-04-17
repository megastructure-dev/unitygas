using System;
using Megastructure.AttributeSystem.Authoring;
using Megastructure.AbilitySystem.Authoring.ModifierMagnitude;

namespace Megastructure.AbilitySystem
{
    [Serializable]
    public struct GameplayEffectModifier
    {
        public AttributeScriptableObject Attribute;
        public EAttributeModifier ModifierOperator;
        public ModifierMagnitudeScriptableObject ModifierMagnitude;
        public float Multiplier;
    }



    public enum EAttributeModifier
    {
        Add, Multiply, Override
    }



}
