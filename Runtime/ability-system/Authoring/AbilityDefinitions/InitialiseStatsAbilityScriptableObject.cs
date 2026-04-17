using System.Collections;
using UnityEngine;

namespace Megastructure.AbilitySystem.Authoring {
    [CreateAssetMenu(menuName = "Gameplay Ability System/Abilities/Stat Initialisation")]
    public class InitialiseStatsAbilityScriptableObject : AbstractAbilityScriptableObject {
        public GameplayEffectScriptableObject[] InitialisationGEs;

        public override AbstractAbilitySpec CreateSpec(AbilitySystemCharacter owner) {
            var spec = new InitialiseStatsAbility(this, owner);
            spec.Level = owner.Level;
            return spec;
        }

        public class InitialiseStatsAbility : AbstractAbilitySpec {
            public InitialiseStatsAbility(AbstractAbilityScriptableObject abilitySO, AbilitySystemCharacter owner) : base(abilitySO, owner) {
                
            }

            public override void CancelAbility() {
            }

            protected override IEnumerator ActivateAbility() {
                // there are no cost or cooldowns associated with this ability - its purpose is to initialize
                // Attribute values on scene load
                InitialiseStatsAbilityScriptableObject abilitySO = Ability as InitialiseStatsAbilityScriptableObject;
                Owner.AttributeSystem.UpdateAttributeCurrentValues();
                Owner.ApplyEffectsToSelf(abilitySO.InitialisationGEs);
                Owner.AttributeSystem.UpdateAttributeCurrentValues();

                yield break;
            }

            protected override IEnumerator PreActivate() {
                yield return null;
            }
        }
    }
}