using System.Collections;
using System.Collections.Generic;
using Megastructure.AbilitySystem.Authoring.Tasks;
using Megastructure.GameplayTags;
using UnityEngine;

namespace Megastructure.AbilitySystem.Authoring {
    public struct AbilityCooldownTime {
        public float TimeRemaining;
        public float TotalDuration;
    }

    

    public abstract class AbstractAbilitySpec {
        /// <summary>
        /// The ability this AbilitySpec is linked to
        /// </summary>
        public AbstractAbilityScriptableObject Ability;

        /// <summary>
        /// The owner of the AbilitySpec - usually the source
        /// </summary>
        protected AbilitySystemCharacter Owner;

        /// <summary>
        /// Ability level
        /// </summary>
        public float Level;

        /// <summary>
        /// Is this AbilitySpec currently active?
        /// </summary>
        public bool isActive;

        public AbilityActivationType activationType;

        public bool IsOnCooldown => CheckCooldown().TimeRemaining > 0;
        
        // tasks owned by this Ability
        private Dictionary<string, AbilityTask> tasks = new();

        public Dictionary<string, AbilityTask> Tasks {
            get => tasks;
        }

        // all we need to do in order to run a task is add it to the Ability's Tasks dictionary;
        // it will be picked up from here and ticked
        public void RunTask(AbilityTask task) {
            // Debug.Log($"<b>[ASC]</b><color=yellow> Activating task {task.taskName}</color>");
            task.taskStatus = AbilityTaskStatus.ACTIVATED;
            Tasks.TryAdd(task.taskName, task);
        }

        /// <summary>
        /// Default constructor.  Initialises the AbilitySpec from the AbstractAbilityScriptableObject
        /// </summary>
        /// <param name="ability">Ability</param>
        /// <param name="owner">Owner - usually the character activating the ability</param>
        public AbstractAbilitySpec(AbstractAbilityScriptableObject ability, AbilitySystemCharacter owner)
        {
            this.Ability = ability;
            this.Owner = owner;

            this.activationType = ability.activationType;
        }

        /// <summary>
        /// Try activating the ability.  Remember to use StartCoroutine() since this 
        /// is a couroutine, to allow abilities to span more than one frame.
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerator TryActivateAbility()
        {
            if (!CanActivateAbility()) yield break;

            isActive = true;
            yield return PreActivate();
            yield return ActivateAbility();
            // EndAbility();
        }

        /// <summary>
        /// Checks if this ability can be activated
        /// </summary>
        /// <returns></returns>
        public virtual bool CanActivateAbility()
        {
            return !isActive
                    && CheckGameplayTags()
                    && CheckCost()
                    && CheckCooldown().TimeRemaining <= 0;
        }

        /// <summary>
        /// Cancels the ability, if it is active
        /// </summary>
        public abstract void CancelAbility();

        /// <summary>
        /// Checks if Gameplay Tag requirements allow activating this ability
        /// </summary>
        /// <returns></returns>
        public virtual bool CheckGameplayTags() {
            // for now, we'll add a pause tag to the player's tag container when the game is paused 
            // and abilities should be blocked
            // if(Owner.gameObject.HasTag("GameState.Pause")) return false;
            
            return AscHasAllTags(Owner, this.Ability.AbilityTags.OwnerTags.RequireTags)
                   && AscHasNoneTags(Owner, this.Ability.AbilityTags.OwnerTags.IgnoreTags)
                   && AscHasAllTags(Owner, this.Ability.AbilityTags.SourceTags.RequireTags)
                   && AscHasNoneTags(Owner, this.Ability.AbilityTags.SourceTags.IgnoreTags);
        }

        /// <summary>
        /// Check if this ability is on cooldown
        /// </summary>
        /// <param name="maxDuration">The maximum duration associated with the Gameplay Effect 
        /// causing ths ability to be on cooldown</param>
        /// <returns></returns>
        public virtual AbilityCooldownTime CheckCooldown()
        {
            float maxDuration = 0;
            if (this.Ability.Cooldown == null) return new AbilityCooldownTime();
            var cooldownTags = this.Ability.Cooldown.gameplayEffectTags.GrantedTags;

            float longestCooldown = 0f;

            // Check if the cooldown tag is granted to the player, and if so, capture the remaining duration for that tag
            for (var i = 0; i < this.Owner.AppliedGameplayEffects.Count; i++)
            {
                var grantedTags = this.Owner.AppliedGameplayEffects[i].spec.GameplayEffect.gameplayEffectTags.GrantedTags;
                for (var iTag = 0; iTag < grantedTags.Length; iTag++)
                {
                    for (var iCooldownTag = 0; iCooldownTag < cooldownTags.Length; iCooldownTag++)
                    {
                        if (grantedTags[iTag] == cooldownTags[iCooldownTag])
                        {
                            // If this is an infinite GE, then return null to signify this is on CD
                            if (this.Owner.AppliedGameplayEffects[i].spec.GameplayEffect.gameplayEffect.DurationPolicy == EDurationPolicy.Infinite) return new AbilityCooldownTime()
                            {
                                TimeRemaining = float.MaxValue,
                                TotalDuration = 0
                            };

                            var durationRemaining = this.Owner.AppliedGameplayEffects[i].spec.DurationRemaining;

                            if (durationRemaining > longestCooldown)
                            {
                                longestCooldown = durationRemaining;
                                maxDuration = this.Owner.AppliedGameplayEffects[i].spec.TotalDuration;
                            }
                        }

                    }
                }
            }

            return new AbilityCooldownTime()
            {
                TimeRemaining = longestCooldown,
                TotalDuration = maxDuration
            };
        }

        /// <summary>
        /// Method to activate before activating this ability.  This method is run after activation checks.
        /// </summary>
        protected virtual IEnumerator PreActivate() {
            yield return null;
        }

        /// <summary>
        /// The logic that dictates what the ability does.  Targeting logic should be placed here.
        /// Gameplay Effects are applied in this method.
        /// </summary>
        /// <returns></returns>
        protected abstract IEnumerator ActivateAbility();

        protected void ApplyCooldown() {
            // create CD GE spec and apply to the entity 
            var cdSpec = Ability.Cooldown == null ? null : Owner.MakeOutgoingSpec(Ability.Cooldown);
            Owner.ApplyGameplayEffectSpecToSelf(cdSpec);
        }
        
        protected void ApplyCost() {
            // create CD GE spec and apply to the entity 
            var costSpec = Ability.Cost == null ? null : Owner.MakeOutgoingSpec(Ability.Cost);
            Owner.ApplyGameplayEffectSpecToSelf(costSpec);
        }

        /// <summary>
        /// Method to run once the ability ends
        /// </summary>
        public virtual void EndAbility()
        {
            // Debug.Log($"[AbstractAbilitySpec] <color=orange>base EndAbility() invoked for ability {Ability.AbilityName}</color>");
            
            this.isActive = false;
            
            // if any tasks are still running, cancel them
            foreach (var kvp in Tasks) {
                var taskName = kvp.Key;
                var task = kvp.Value;

                // if this task is still in progress, cancel it
                if (task.taskStatus is 
                        AbilityTaskStatus.ACTIVATED or 
                        AbilityTaskStatus.RUNNING or 
                        AbilityTaskStatus.PAUSED) {
                    
                    // Debug.Log($"[AbstractAbilitySpec] <color=orange>EndAbility() is canceling non-ended task : " +
                    //                      $"{Ability.AbilityName}.{taskName}</color>");
                    
                    task.Cancel();
                }
            }
        }

        public void TickTasks(float deltaTime) {
            foreach (var kvp in tasks) {
                var taskName = kvp.Key;
                var task = kvp.Value;
                
                // if the task is ACTIVATED and not RUNNING yet, start the task
                if (task.taskStatus == AbilityTaskStatus.ACTIVATED) {
                    task.StartTask();
                }

                // if the task is paused, skip ticking it
                if (task.taskStatus == AbilityTaskStatus.PAUSED) {
                    continue;
                }
                
                // Debug.Log($"[AbstractAbilitySpec] <color=magenta>Ticking task {taskName}...</color>");
                if (task.taskStatus == AbilityTaskStatus.RUNNING) {
                    task.TickTask(deltaTime);
                }
            }
        }

        public void CleanInactiveTasks() {
            // if any tasks are completed or canceled, mark them for removal from our running task dictionary
            List<string> inactiveTasks = new();
            foreach (var kvp in tasks) {
                var taskName = kvp.Key;
                var task = kvp.Value;

                if (task.taskStatus is 
                    AbilityTaskStatus.CANCELED or 
                    AbilityTaskStatus.COMPLETED) {
                    
                    inactiveTasks.Add(taskName); 
                }
            }

            // remove all inactive tasks
            foreach (var taskName in inactiveTasks) {
                tasks.Remove(taskName);
            }
        }

        /// <summary>
        /// Checks whether the activating character has enough resources to activate this ability
        /// </summary>
        /// <returns></returns>
        public virtual bool CheckCost()
        {
            if (this.Ability.Cost == null) return true;
            var geSpec = this.Owner.MakeOutgoingSpec(this.Ability.Cost, this.Level);
            // If this isn't an instant cost, then assume it passes cooldown check
            if (geSpec.GameplayEffect.gameplayEffect.DurationPolicy != EDurationPolicy.Instant) return true;

            for (var i = 0; i < geSpec.GameplayEffect.gameplayEffect.Modifiers.Length; i++)
            {
                var modifier = geSpec.GameplayEffect.gameplayEffect.Modifiers[i];

                // Only worry about additive.  Anything else passes.
                if (modifier.ModifierOperator != EAttributeModifier.Add) continue;
                var costValue = (modifier.ModifierMagnitude.CalculateMagnitude(geSpec) * modifier.Multiplier).GetValueOrDefault();

                this.Owner.AttributeSystem.GetAttributeValue(modifier.Attribute, out var attributeValue);

                // The total attribute after accounting for cost should be >= 0 for the cost check to succeed
                if (attributeValue.CurrentValue + costValue < 0) return false;

            }
            return true;
        }

        /// <summary>
        /// Checks if an Ability System Character has all the listed tags
        /// </summary>
        /// <param name="asc">Ability System Character</param>
        /// <param name="tags">List of tags to check</param>
        /// <returns>True, if the Ability System Character has all tags</returns>
        protected virtual bool AscHasAllTags(AbilitySystemCharacter asc, GameplayTagScriptableObject[] tags)
        {
            // If the input ASC is not valid, assume check passed
            if (!asc) return true;

            // If the input GameObject has no tag container, assume check passed
            if (!asc.gameObject.HasGameplayTagContainer()) return true;

            if (asc.gameObject.HasEveryTag(tags)) return true;
            
            return false;
        }

        /// <summary>
        /// Checks if an Ability System Character has none of the listed tags
        /// </summary>
        /// <param name="asc">Ability System Character</param>
        /// <param name="tags">List of tags to check</param>
        /// <returns>True, if the Ability System Character has none of the tags</returns>
        protected virtual bool AscHasNoneTags(AbilitySystemCharacter asc, GameplayTagScriptableObject[] tags)
        {
            // If the input ASC is not valid, assume check passed
            if (!asc) return true;

            // If the input GameObject has no tag container, assume check passed
            if (!asc.gameObject.HasGameplayTagContainer()) return true;

            if (asc.gameObject.HasNoTags(tags)) return true;
            
            return false;
        }
    }
}