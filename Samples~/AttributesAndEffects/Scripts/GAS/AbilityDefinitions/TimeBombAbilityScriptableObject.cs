using System.Collections;
using Megastructure.AbilitySystem.Authoring;
using Megastructure.AbilitySystem.Authoring.Tasks;
using Megastructure.GameplayTags;
using UnityEngine;

namespace Megastructure.AbilitySystem.Samples.AttributesAndEffects {
    [CreateAssetMenu(menuName = "SampleScene/GAS/Abilities/Time Bomb Ability")]
    public class TimeBombAbilityScriptableObject : AbstractAbilityScriptableObject {
        [SerializeField] private GameplayEffectScriptableObject initialDamageEffect;
        [SerializeField] private GameplayEffectScriptableObject detonationEffect;
        [SerializeField] private GameplayTagScriptableObject timeBombActiveTag;
        [SerializeField] private float fuseTime = 2f;
        
        public float FuseTime => fuseTime;

        public override AbstractAbilitySpec CreateSpec(AbilitySystemCharacter owner) {
            TimeBombAbilitySpec spec = new TimeBombAbilitySpec(this, owner);
            spec.Level = owner.Level;
            return spec;
        }
        
        public class TimeBombAbilitySpec : AbstractAbilitySpec {
            private TimeBombAbilityScriptableObject typedAbility;
            private TimerTask activeTask;

            public TimerTask ActiveTask => activeTask;

            public TimeBombAbilitySpec(AbstractAbilityScriptableObject abilitySO, AbilitySystemCharacter owner)
                : base(abilitySO, owner) {
                typedAbility = (TimeBombAbilityScriptableObject)abilitySO;
            }

            public override void CancelAbility() {
                Owner.gameObject.RemoveTag(typedAbility.timeBombActiveTag);
                if (activeTask != null && activeTask.taskStatus == AbilityTaskStatus.RUNNING) {
                    activeTask.Cancel();
                }
                activeTask = null;
            }

            protected override IEnumerator PreActivate() {
                yield return null;
            }

            protected override IEnumerator ActivateAbility() {
                ApplyCost();
                ApplyCooldown();
                Owner.ApplyEffectToSelf(typedAbility.initialDamageEffect);
                Owner.gameObject.AddTag(typedAbility.timeBombActiveTag);

                activeTask = TimerTask.Create(Owner, this, typedAbility.fuseTime);
                activeTask.OnTaskComplete += OnFuseComplete;
                RunTask(activeTask);

                yield return null;
            }

            private void OnFuseComplete(AbilityTask task) {
                Owner.ApplyEffectToSelf(typedAbility.detonationEffect);
                Owner.gameObject.RemoveTag(typedAbility.timeBombActiveTag);
                activeTask = null;
                EndAbility();
            }
        }
    }
}