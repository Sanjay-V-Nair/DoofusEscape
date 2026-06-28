using System.Collections.Generic;
using UnityEngine;

namespace DoofusEscape.AnimatorSystem {
    [CreateAssetMenu(menuName = "After/AnimatorSO/CharacterAnimatorSO")]
    public class CharacterAnimatorSO : AnimatorSO {
        
        [SerializeField] private List<AnimatorKeyVal> animatorKeyVals;

        public override string GetAnimationTrigger(string animName) {
            foreach(var kvp in animatorKeyVals){
                if(kvp.key == animName) return kvp.val;
            }
            return string.Empty;
        }
    }
}