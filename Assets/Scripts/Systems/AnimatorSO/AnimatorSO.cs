using UnityEngine;

namespace DoofusEscape.AnimatorSystem{
    
    public abstract class AnimatorSO: ScriptableObject {
         public abstract string GetAnimationTrigger(string animName);
    }

}