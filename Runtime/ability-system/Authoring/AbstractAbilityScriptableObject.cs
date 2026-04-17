using System;
using Megastructure.AbilitySystem.Authoring;
using UnityEngine;

namespace Megastructure.AbilitySystem.Authoring
{

    public abstract class AbstractAbilityScriptableObject : ScriptableObject
    {
        /// <summary>
        /// Name of this ability
        /// </summary>
        [SerializeField] private string abilityName;

        public AbilityActivationType activationType = AbilityActivationType.ON_DEMAND;

        /// <summary>
        /// Tags for this ability
        /// </summary>
        [SerializeField] public AbilityTags AbilityTags;

        /// <summary>
        /// The GameplayEffect that defines the cost associated with activating the ability
        /// </summary>
        /// <param name="owner">Usually the character activating this ability</param>
        /// <returns></returns>
        [SerializeField] public GameplayEffectScriptableObject Cost;

        /// <summary>
        /// The GameplayEffect that defines the cooldown associated with this ability
        /// </summary>
        /// <param name="owner">Usually the character activating this ability</param>
        /// <returns></returns>
        [SerializeField] public GameplayEffectScriptableObject Cooldown;

        /// <summary>
        /// Name of this ability
        /// </summary>
        public string AbilityName {
            get => abilityName;
            set => abilityName = value;
        }

        /// <summary>
        /// Creates the Ability Spec (the instantiation of the ability)
        /// </summary>
        /// <param name="owner">Usually the character casting this ability</param>
        /// <returns>Ability Spec</returns>
        public abstract AbstractAbilitySpec CreateSpec(AbilitySystemCharacter owner);
    }
    
    [Serializable]
    public enum AbilityActivationType {
        ACTIVE_BY_DEFAULT,
        ON_DEMAND
    }
}