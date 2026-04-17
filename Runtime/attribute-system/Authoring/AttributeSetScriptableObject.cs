using System.Collections.Generic;
using UnityEngine;

namespace Megastructure.AttributeSystem.Authoring {
    
    [CreateAssetMenu(menuName = "Gameplay Ability System/Attribute/Attribute Set")]
    public class AttributeSetScriptableObject : ScriptableObject {
        [SerializeField] private List<AttributeScriptableObject> attributes;

        public List<AttributeScriptableObject> Attributes {
            get => attributes;
            set => attributes = value;
        }
    }
}