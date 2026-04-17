using Megastructure.AbilitySystem.Authoring;
using Megastructure.AttributeSystem.Authoring;
using Megastructure.AttributeSystem.Components;
using Megastructure.GameplayTags;
using UnityEngine;

namespace Megastructure.AbilitySystem.Samples.AttributesAndEffects {
    public class SceneController : MonoBehaviour {
        [Header("Player References")]
        [SerializeField] private AbilitySystemCharacter playerASC;

        [Header("Attribute References")]
        [SerializeField] private AttributeScriptableObject healthAttribute;
        [SerializeField] private AttributeScriptableObject maxHealthAttribute;
        [SerializeField] private AttributeScriptableObject manaAttribute;
        [SerializeField] private AttributeScriptableObject maxManaAttribute;
        [SerializeField] private AttributeScriptableObject incomingDamageMultAttribute;

        [Header("Abilities")]
        [SerializeField] private InitialiseStatsAbilityScriptableObject initStatsAbility;
        [SerializeField] private SimpleAbilityScriptableObject healAbility;
        [SerializeField] private TimeBombAbilityScriptableObject timeBombAbility;

        [Header("Direct-Apply Effects")]
        [SerializeField] private GameplayEffectScriptableObject manaRegenGE;
        [SerializeField] private GameplayEffectScriptableObject poisonGE;
        [SerializeField] private GameplayEffectScriptableObject shieldGE;

        [Header("Status Tags")]
        [SerializeField] private GameplayTagScriptableObject poisonedTag;
        [SerializeField] private GameplayTagScriptableObject shieldedTag;
        [SerializeField] private GameplayTagScriptableObject healOnCooldownTag;
        [SerializeField] private GameplayTagScriptableObject timeBombActiveTag;

        private AbstractAbilitySpec healSpec;
        private AbstractAbilitySpec timeBombSpec;

        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private bool stylesInitialized;

        private void InitStyles() {
            if (stylesInitialized) return;
            stylesInitialized = true;

            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 22 };
            buttonStyle = new GUIStyle(GUI.skin.button) {
                fontSize = 22,
                fixedHeight = 48
            };
        }

        private void Start() {
            AbstractAbilitySpec initStatsSpec = initStatsAbility.CreateSpec(playerASC);
            playerASC.GrantAbility(initStatsSpec);

            healSpec = healAbility.CreateSpec(playerASC);
            playerASC.GrantAbility(healSpec);

            timeBombSpec = timeBombAbility.CreateSpec(playerASC);
            playerASC.GrantAbility(timeBombSpec);

            playerASC.ApplyEffectToSelf(manaRegenGE);
        }

        private void OnGUI() {
            InitStyles();

            AttributeSystemComponent attributeSystem = playerASC.AttributeSystem;
            float health = attributeSystem.GetCurrentValue(healthAttribute);
            float maxHealth = attributeSystem.GetCurrentValue(maxHealthAttribute);
            float mana = attributeSystem.GetCurrentValue(manaAttribute);
            float maxMana = attributeSystem.GetCurrentValue(maxManaAttribute);
            float damageMult = attributeSystem.GetCurrentValue(incomingDamageMultAttribute);

            float panelWidth = 360f;
            float panelHeight = 460f;
            float x = (Screen.width - panelWidth) * 0.5f;
            float y = (Screen.height - panelHeight) * 0.5f;
            GUILayout.BeginArea(new Rect(x, y, panelWidth, panelHeight));

            GUILayout.Label($"Health: {health:F0}/{maxHealth:F0}", labelStyle);
            GUILayout.Label($"Mana: {mana:F0}/{maxMana:F0}", labelStyle);

            if (damageMult < 1f) {
                GUILayout.Label($"Damage Taken: {damageMult * 100f:F0}%", labelStyle);
            }

            GUILayout.Space(14);

            DrawHealButton();
            DrawTimeBombButton();

            GUILayout.Space(14);

            if (GUILayout.Button("Poison", buttonStyle)) {
                playerASC.ApplyEffectToSelf(poisonGE);
            }

            if (GUILayout.Button("Shield", buttonStyle)) {
                playerASC.ApplyEffectToSelf(shieldGE);
            }

            GUILayout.Space(14);

            DrawStatusTags();

            GUILayout.EndArea();
        }

        private void DrawHealButton() {
            bool canActivate = healSpec.CanActivateAbility();
            bool hasCost = healSpec.CheckCost();

            string label;
            if (healSpec.IsOnCooldown) {
                label = $"Heal ({healSpec.CheckCooldown().TimeRemaining:F1}s)";
            } else if (!hasCost) {
                label = "Heal (No Mana)";
            } else {
                label = "Heal (20 MP)";
            }

            GUI.enabled = canActivate;
            if (GUILayout.Button(label, buttonStyle)) {
                StartCoroutine(healSpec.TryActivateAbility());
            }
            GUI.enabled = true;
        }

        private void DrawTimeBombButton() {
            TimeBombAbilityScriptableObject.TimeBombAbilitySpec typedSpec = timeBombSpec as TimeBombAbilityScriptableObject.TimeBombAbilitySpec;
            bool canActivate = timeBombSpec.CanActivateAbility();
            bool hasCost = timeBombSpec.CheckCost();

            string label;
            if (timeBombSpec.isActive && typedSpec?.ActiveTask != null) {
                label = $"Time Bomb ({typedSpec.ActiveTask.TimeRemaining:F1}s...)";
            } else if (timeBombSpec.IsOnCooldown) {
                label = $"Time Bomb ({timeBombSpec.CheckCooldown().TimeRemaining:F1}s)";
            } else if (!hasCost) {
                label = "Time Bomb (No Mana)";
            } else {
                label = "Time Bomb (15 MP)";
            }

            GUI.enabled = canActivate;
            if (GUILayout.Button(label, buttonStyle)) {
                StartCoroutine(timeBombSpec.TryActivateAbility());
            }
            GUI.enabled = true;
        }

        private void DrawStatusTags() {
            GameObject go = playerASC.gameObject;
            string status = "";

            if (go.HasTag(poisonedTag)) status += "[Poisoned] ";
            if (go.HasTag(shieldedTag)) status += "[Shielded] ";
            if (go.HasTag(healOnCooldownTag)) status += "[Heal on Cooldown] ";
            if (go.HasTag(timeBombActiveTag)) status += "[Time Bomb Active] ";

            if (!string.IsNullOrEmpty(status)) {
                GUILayout.Label(status.Trim(), labelStyle);
            }
        }
    }
}