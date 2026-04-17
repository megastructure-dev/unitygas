using System;
using Megastructure.AbilitySystem.Authoring;
using Megastructure.GameplayTags;

namespace Megastructure.AbilitySystem
{
    [Serializable]
    public struct ConditionalGameplayEffectContainer
    {
        public GameplayEffectScriptableObject GameplayEffect;
        public GameplayTagScriptableObject[] RequiredTargetTags;
        public GameplayTagScriptableObject[] RequiredSourceTags;
    }

}
