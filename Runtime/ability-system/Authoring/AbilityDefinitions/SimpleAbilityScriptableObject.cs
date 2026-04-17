using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Megastructure.AbilitySystem.Authoring
{
    /// <summary>
    /// Simple Ability that applies a list of GameplayEffects to the activating character
    /// </summary>
    [CreateAssetMenu(menuName = "Gameplay Ability System/Abilities/Simple Ability")]
    public class SimpleAbilityScriptableObject : AbstractAbilityScriptableObject
    {
        /// <summary>
        /// Gameplay Effect to apply
        /// </summary>
        public List<GameplayEffectScriptableObject> GameplayEffects;

        /// <summary>
        /// Creates the Ability Spec, which is instantiated for each character.
        /// </summary>
        /// <param name="owner"></param>
        /// <returns></returns>
        public override AbstractAbilitySpec CreateSpec(AbilitySystemCharacter owner)
        {
            var spec = new SimpleAbilitySpec(this, owner);
            spec.Level = owner.Level;
            return spec;
        }

        /// <summary>
        /// The Ability Spec is the instantiation of the ability.  Since the Ability Spec
        /// is instantiated for each character, we can store stateful data here.
        /// </summary>
        public class SimpleAbilitySpec : AbstractAbilitySpec {
            private SimpleAbilityScriptableObject typedAbilityDefinition;
            public SimpleAbilitySpec(AbstractAbilityScriptableObject abilitySO, AbilitySystemCharacter owner) : base(abilitySO, owner) {
                typedAbilityDefinition = (SimpleAbilityScriptableObject)abilitySO;
            }

            /// <summary>
            /// What to do when the ability is cancelled.  We don't care about there for this example.
            /// </summary>
            public override void CancelAbility() { }

            /// <summary>
            /// What happens when we activate the ability.
            /// 
            /// In this example, we apply the cost and cooldown, and then we apply the main
            /// gameplay effects
            /// </summary>
            /// <returns></returns>
            protected override IEnumerator ActivateAbility() {
                ApplyCost();
                ApplyCooldown();

                Owner.ApplyEffectsToSelf(typedAbilityDefinition.GameplayEffects);
                
                EndAbility();

                yield return null;
            }

            /// <summary>
            /// Logic to execute before activating the ability.  We don't need to do anything here
            /// for this example.
            /// </summary>
            /// <returns></returns>

            protected override IEnumerator PreActivate()
            {
                yield return null;
            }
        }
    }

}