using Megastructure.GameplayTags;
using UnityEngine;

namespace Megastructure.AbilitySystem.Authoring.ModifierMagnitude {
    [CreateAssetMenu(menuName = "Gameplay Ability System/Modifier Magnitude/Tag Count Backed")]
    /**
     * This ModifierMagnitude will calculate a result based on the number of tag instances on the host GameObject.
     *
     * Its calculation formula will look like :
     *
     *  if(maxTag is provided && maxTag is present on GameObject):
     *      tagCount = maxTagCount;
     *  else:
     *      tagCount = GameObject.GetTagValue(baseTag)
     *  calculation = tagCount * multiplierPerTagInstance * baseValueAttribute.CurrentValue;
     *
     * For example, Ship1's passive stack pop ability deals damage and adds stun duration per passive stack. In
     * this case, we'd provide a maxTag (PassiveMark tag) and its count will be 4. We can also add an
     * Ability1StunBaseDuration attribute to the ship, so we can use this same modifier for both damage and stun duration.
     *
     * In the case of damage, let's say the character's base damage is 10 and the ratio per stack is 0.25.
     * The possible calculation values will be :
     *
     * 1 stack:
     *  calculation = 1 * 0.25 * 10 = 2.5 damage
     * 2 stacks:
     *  calculation = 2 * 0.25 * 10 = 5 damage
     * 3 stacks:
     *  calculation = 3 * 0.25 * 10 = 7.5 damage
     * max stacks:
     *  calculation = 4 * 0.25 * 10 = 10 damage
     *
     * In the case of stun duration, let's say the character's base duration attribute value is 1 (second)
     * and the ratio per stack is 0.25 (adding 1/4 second stun per passive stack).
     * The possible calculation values will be :
     *
     * 1 stack:
     *  calculation = 1 * 0.25 * 1 = 0.25 seconds
     * 2 stacks:
     *  calculation = 2 * 0.25 * 1 = 0.5 seconds
     * 3 stacks:
     *  calculation = 3 * 0.25 * 1 = 0.75 seconds
     * max stacks:
     *  calculation = 4 * 0.25 * 1 = 1 second
     * 
     */
    public class TagCountBackedModifierMagnitude : AttributeBackedModifierMagnitude {

        [Header("Tag Configuration")] 
        [SerializeField] private GameplayTagScriptableObject tagToCount;
        [SerializeField] private GameplayTagScriptableObject maxStackTag;
        [SerializeField] private int maxTagValue;
        
        [Tooltip("This is multiplied with the baseValueAttribute in order to get a value per tag instance")]
        [SerializeField] private float multiplierPerTagInstance;

        [SerializeField] private ECaptureAttributeFrom countTagsFrom;
        
        public override void Initialise(GameplayEffectSpec spec) {
            spec.Source.AttributeSystem.GetAttributeValue(BaseValueAttribute, out var attribute);
            spec.SourceCapturedAttribute = attribute;
        }

        public override float? CalculateMagnitude(GameplayEffectSpec spec) {
            // Debug.Log($"[{name}] Calculating value : GE=[{spec.GameplayEffect.name}], source=[{spec.Source}], target=[{spec.Target}]");
            var attributeValue =
                GetCapturedAttribute(spec, CaptureAttributeFrom, CaptureAttributeWhen, BaseValueAttribute)
                    .GetValueOrDefault().CurrentValue;

            GameObject tagSource = countTagsFrom == ECaptureAttributeFrom.Target
                ? spec.Target.gameObject
                : spec.Source.gameObject;

            int tagCount;
            if (maxStackTag != null && tagSource.HasTag(maxStackTag)) {
                tagCount = maxTagValue;
            }
            else {
                tagSource.GetTagValue(tagToCount, out tagCount);
            }
            
            // Debug.Log($"[{name}] Found {tagCount} stacks on GameObject {spec.Target.gameObject.name}");

            var calculationValue = tagCount * multiplierPerTagInstance * attributeValue;
            // Debug.Log($"[{name}] Calculation value : {calculationValue}");
            return calculationValue;
        }
    }
}