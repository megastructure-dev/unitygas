using System.Collections.Generic;
using System.Linq;
using Megastructure.AttributeSystem.Authoring;
using Megastructure.AttributeSystem.Components;
using Megastructure.AbilitySystem.Authoring;
using Megastructure.GameplayTags;
using UnityEngine;

namespace Megastructure.AbilitySystem
{
    public class AbilitySystemCharacter : MonoBehaviour
    {
        [SerializeField]
        protected AttributeSystemComponent _attributeSystem;
        public AttributeSystemComponent AttributeSystem { get { return _attributeSystem; } set { _attributeSystem = value; } }
        public List<GameplayEffectContainer> AppliedGameplayEffects = new List<GameplayEffectContainer>();
        public List<AbstractAbilitySpec> GrantedAbilities = new List<AbstractAbilitySpec>();
        public float Level;

        public void GrantAbility(AbstractAbilitySpec spec)
        {
            this.GrantedAbilities.Add(spec);
            
            // if this newly-granted ability should be active, activate it
            if (spec.activationType == AbilityActivationType.ACTIVE_BY_DEFAULT) {
                StartCoroutine(spec.TryActivateAbility());
            }
        }

        public void ClearGrantedAbilities() {
            foreach (var spec in GrantedAbilities) {
                spec.CancelAbility();
            }
            ClearAppliedGameplayEffects();
            GrantedAbilities.Clear();
        }

        private void ClearAppliedGameplayEffects() {
            foreach (var gec in AppliedGameplayEffects) {
                // remove tags granted by this GE
                gameObject.RemoveAllTags(gec.spec.GameplayEffect.gameplayEffectTags.GrantedTags);
            }
            
            // after clearing all tags, we can clear the collection
            AppliedGameplayEffects.Clear();
        }

        public void RemoveAbilitiesWithTag(GameplayTagScriptableObject tag)
        {
            for (var i = GrantedAbilities.Count - 1; i >= 0; i--)
            {
                if (GrantedAbilities[i].Ability.AbilityTags.AssetTag == tag)
                {
                    GrantedAbilities.RemoveAt(i);
                }
            }
        }


        /// <summary>
        /// Applies the gameplay effect spec to self
        /// </summary>
        /// <param name="geSpec">GameplayEffectSpec to apply</param>
        public bool ApplyGameplayEffectSpecToSelf(GameplayEffectSpec geSpec)
        {
            if (geSpec == null) return true;
            
            // Debug.Log($"Applying GE; source=[{geSpec.Source}], target=[{geSpec.Target}]");
            
            // check the host GE's tag requirements
            if (!CheckTagRequirementsMet(geSpec)) return false;

            List<ConditionalGameplayEffectContainer> conditionalGEsToRun = new();
            
            // if the host GE is able to run, check requirements for any conditional GEs
            foreach (var cge in geSpec.GameplayEffect.gameplayEffect.ConditionalGameplayEffects) {
                bool hasSourceTags = false, hasTargetTags = false;

                if (cge.RequiredSourceTags == null || cge.RequiredSourceTags.Length == 0) {
                    // if we have a null or empty list, consider the condition satisfied
                    hasSourceTags = true;
                }
                else {
                    hasSourceTags = geSpec.Source.gameObject.HasEveryTag(cge.RequiredSourceTags);
                }
                
                if (cge.RequiredTargetTags == null || cge.RequiredTargetTags.Length == 0) {
                    // if we have a null or empty list, consider the condition satisfied
                    hasTargetTags = true;
                }
                else {
                    hasTargetTags = geSpec.Target.gameObject.HasEveryTag(cge.RequiredTargetTags);
                }
                
                if (hasSourceTags && hasTargetTags) {
                    // if we have every tag, add the GE to the list to be applied after the host GE is finished
                    conditionalGEsToRun.Add(cge);
                }
                
            }
            
            // if this GE is configured to remove other GEs, check applied GEs for matching tag
            var removeEffectsWithTag = geSpec.GameplayEffect.gameplayEffectTags.RemoveGameplayEffectsWithTag;
            List<GameplayEffectContainer> toRemove = AppliedGameplayEffects.FindAll(x =>
                removeEffectsWithTag.Contains(x.spec.GameplayEffect.gameplayEffectTags.AssetTag)
            );
            foreach (var ge in toRemove) {
                gameObject.RemoveAllTags(ge.spec.GameplayEffect.gameplayEffectTags.GrantedTags);
                AppliedGameplayEffects.Remove(ge);
                // Debug.Log($"Removed GameplayEffect {ge.spec.GameplayEffect.name}");
            }
            
            switch (geSpec.GameplayEffect.gameplayEffect.DurationPolicy)
            {
                case EDurationPolicy.HasDuration:
                case EDurationPolicy.Infinite:
                    ApplyDurationalGameplayEffect(geSpec);
                    break;
                case EDurationPolicy.Instant:
                    ApplyInstantGameplayEffect(geSpec);
                    break;
            }
            
            // run any conditional gameplay effects AFTER the top-level effect has run; may need to change this again
            foreach (var cge in conditionalGEsToRun) {
                var spec = MakeOutgoingSpec(cge.GameplayEffect, geSpec.Source);
                spec.SetTarget(geSpec.Target);
                ApplyGameplayEffectSpecToSelf(spec);
            }

            return true;
        }

        public void ApplyEffectToSelf(GameplayEffectScriptableObject ge) {
            if (ge == null) return;
            ApplyGameplayEffectSpecToSelf(MakeOutgoingSpec(ge));
        }

        public void ApplyEffectsToSelf(IEnumerable<GameplayEffectScriptableObject> effects) {
            if (effects == null) return;
            foreach (var ge in effects) {
                ApplyGameplayEffectSpecToSelf(MakeOutgoingSpec(ge));
            }
        }
        
        public void ApplyEffectTo(AbilitySystemCharacter target, GameplayEffectScriptableObject ge) {
            if (target == null || ge == null) return;
            target.ApplyGameplayEffectSpecToSelf(MakeOutgoingSpec(ge));
        }

        public void ApplyEffectsTo(AbilitySystemCharacter target, IEnumerable<GameplayEffectScriptableObject> effects) {
            if (target == null || effects == null) return;
            foreach (var ge in effects) {
                target.ApplyGameplayEffectSpecToSelf(MakeOutgoingSpec(ge));
            }
        }
        
        public GameplayEffectSpec MakeOutgoingSpec(GameplayEffectScriptableObject GameplayEffect, float? level = 1f)
        {
            level = level ?? this.Level;
            return GameplayEffectSpec.CreateNew(
                GameplayEffect: GameplayEffect,
                Source: this,
                Level: level.GetValueOrDefault(1));
        }

        public GameplayEffectSpec MakeOutgoingSpec(GameplayEffectScriptableObject GameplayEffect,
            AbilitySystemCharacter source, AbilitySystemCharacter target, float? level = 1f) {
            level = level ?? this.Level;
            return GameplayEffectSpec.CreateNew(
                GameplayEffect: GameplayEffect,
                Source: source,
                Target: target,
                Level: level.GetValueOrDefault(1)
            );
        }
        
        public GameplayEffectSpec MakeOutgoingSpec(GameplayEffectScriptableObject GameplayEffect, 
            AbilitySystemCharacter source, float? level = 1f)
        {
            level = level ?? this.Level;
            return GameplayEffectSpec.CreateNew(
                GameplayEffect: GameplayEffect,
                Source: source,
                Level: level.GetValueOrDefault(1));
        }

        bool CheckTagRequirementsMet(GameplayEffectSpec geSpec) {
            // Debug.Log($"Checking tags for GameplayEffect {geSpec.GameplayEffect.name}");
            
            var requireTags = geSpec.GameplayEffect.gameplayEffectTags.ApplicationTagRequirements.RequireTags;
            var ignoreTags = geSpec.GameplayEffect.gameplayEffectTags.ApplicationTagRequirements.IgnoreTags;
            
            if (!gameObject.HasEveryTag(requireTags)) {
                // Debug.Log($"Tags missing from Required list : " +
                //           $"{string.Join<GameplayTagScriptableObject>(',', requireTags)}");
                return false;
            }
            
            if (gameObject.HasAnyTags(ignoreTags)) {
                // Debug.Log($"Tags present on Ignore list : " +
                //                      $"{string.Join<GameplayTagScriptableObject>(',', ignoreTags)}");
                return false;
            }

            return true;
        }

        void ApplyInstantGameplayEffect(GameplayEffectSpec spec)
        {
            for (var i = 0; i < spec.GameplayEffect.gameplayEffect.Modifiers.Length; i++)
            {
                var modifier = spec.GameplayEffect.gameplayEffect.Modifiers[i];
                var magnitude = (modifier.ModifierMagnitude.CalculateMagnitude(spec) * modifier.Multiplier).GetValueOrDefault();
                var attribute = modifier.Attribute;
                this.AttributeSystem.GetAttributeValue(attribute, out var attributeValue);

                switch (modifier.ModifierOperator)
                {
                    case EAttributeModifier.Add:
                        // Debug.Log($"ADD modifier applied to attribute " +
                        //           $"{attributeValue.Attribute.name} with value {magnitude}");
                        attributeValue.BaseValue += magnitude;
                        break;
                    case EAttributeModifier.Multiply:
                        // Debug.Log($"MULTIPLY modifier applied to attribute " +
                        //           $"{attributeValue.Attribute.name} with value {magnitude}");
                        attributeValue.BaseValue *= magnitude;
                        break;
                    case EAttributeModifier.Override:
                        // Debug.Log($"OVERRIDE modifier applied to attribute " +
                        //           $"{attributeValue.Attribute.name} with value {magnitude}");
                        attributeValue.BaseValue = magnitude;
                        break;
                }
                this.AttributeSystem.SetAttributeBaseValue(attribute, attributeValue.BaseValue);
            }
        }
        
        void ApplyDurationalGameplayEffect(GameplayEffectSpec spec)
        {
            var modifiersToApply = new List<GameplayEffectContainer.ModifierContainer>();
            for (var i = 0; i < spec.GameplayEffect.gameplayEffect.Modifiers.Length; i++)
            {
                var modifier = spec.GameplayEffect.gameplayEffect.Modifiers[i];
                var magnitude = (modifier.ModifierMagnitude.CalculateMagnitude(spec) * modifier.Multiplier).GetValueOrDefault();
                var attributeModifier = new AttributeModifier();
                switch (modifier.ModifierOperator)
                {
                    case EAttributeModifier.Add:
                        attributeModifier.Add = magnitude;
                        break;
                    case EAttributeModifier.Multiply:
                        attributeModifier.Multiply = magnitude;
                        break;
                    case EAttributeModifier.Override:
                        attributeModifier.Override = magnitude;
                        break;
                }
                modifiersToApply.Add(new GameplayEffectContainer.ModifierContainer() { Attribute = modifier.Attribute, Modifier = attributeModifier });
            }
            AppliedGameplayEffects.Add(new GameplayEffectContainer() { spec = spec, modifiers = modifiersToApply.ToArray() });
            
            // add all of the tags granted by this GE to the gameobject's tag container so we can easily access them
            gameObject.AddAllTags(spec.GameplayEffect.gameplayEffectTags.GrantedTags);
        }

        void UpdateAttributeSystem()
        {
            // Set Current Value to Base Value (default position if there are no GE affecting that attribute)
            for (var i = 0; i < this.AppliedGameplayEffects.Count; i++)
            {
                var modifiers = this.AppliedGameplayEffects[i].modifiers;
                for (var m = 0; m < modifiers.Length; m++)
                {
                    var modifier = modifiers[m];
                    AttributeSystem.UpdateAttributeModifiers(modifier.Attribute, modifier.Modifier, out _);
                }
            }
        }

        void TickGameplayEffects()
        {
            for (var i = 0; i < this.AppliedGameplayEffects.Count; i++)
            {
                var ge = this.AppliedGameplayEffects[i].spec;

                // Can't tick instant GE
                if (ge.GameplayEffect.gameplayEffect.DurationPolicy == EDurationPolicy.Instant) continue;

                // Update time remaining.  Strictly, it's only really valid for durational GE, but calculating for infinite GE isn't harmful
                ge.UpdateRemainingDuration(Time.deltaTime);

                // Tick the periodic component
                ge.TickPeriodic(Time.deltaTime, out var executePeriodicTick);
                if (executePeriodicTick)
                {
                    ApplyInstantGameplayEffect(ge);
                }
            }
        }

        void CleanGameplayEffects()
        {
            List<GameplayEffectContainer> toRemove = AppliedGameplayEffects.FindAll(x =>
                (x.spec.GameplayEffect.gameplayEffect.DurationPolicy == EDurationPolicy.HasDuration &&
                 x.spec.DurationRemaining <= 0)
            );

            foreach (var ge in toRemove) {
                gameObject.RemoveAllTags(ge.spec.GameplayEffect.gameplayEffectTags.GrantedTags);
                AppliedGameplayEffects.Remove(ge);
            }
        }

        // called every Update() - if there are active ability specs, tick their tasks
        private void TickActiveAbilities(float deltaTime) {
            foreach (var abilitySpec in GrantedAbilities) {
                if (abilitySpec.isActive) {
                    abilitySpec.TickTasks(deltaTime);
                }
            }
        }

        private void CleanAbilityTasks() {
            foreach (var abilitySpec in GrantedAbilities) {
                if (abilitySpec.isActive) {
                    abilitySpec.CleanInactiveTasks();
                }
            }
        }

        private void OnEnable() {
            this.AttributeSystem.ResetAll();
            AppliedGameplayEffects.Clear();
        }

        void Update()
        {
            // Reset all attributes to 0
            this.AttributeSystem.ResetAttributeModifiers();
            UpdateAttributeSystem();

            TickActiveAbilities(Time.deltaTime);

            TickGameplayEffects();
            CleanGameplayEffects();
        }

        private void LateUpdate() {
            // clean AbilityTasks here (after everything has run for the frame)
            CleanAbilityTasks();
        }
    }
}


namespace Megastructure.AbilitySystem
{
    public class GameplayEffectContainer
    {
        public GameplayEffectSpec spec;
        public ModifierContainer[] modifiers;

        public class ModifierContainer
        {
            public AttributeScriptableObject Attribute;
            public AttributeModifier Modifier;
        }
    }
}