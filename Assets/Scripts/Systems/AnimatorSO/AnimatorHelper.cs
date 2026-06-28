using System;
using System.Collections.Generic;
using UnityEngine;

namespace DoofusEscape.AnimatorSystem {
    public class AnimatorHelper : MonoBehaviour{
        
        #region Singleton
        public static AnimatorHelper Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Init() => Instance = default;

        private void Awake() {
            if (Instance != null && Instance != this) {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        #endregion

        [SerializeField] private List<AnimatorSO> characterAnimatorSO;

        public string Get <T>(string animName) where T : AnimatorSO {
            foreach (var animator in characterAnimatorSO) {
                if (animator is T typedAnimator) {
                    return typedAnimator.GetAnimationTrigger(animName);
                }
            }

            Debug.LogWarning($"Animator of type {typeof(T)} not found.");
            return null;
        }


    }

    [Serializable]
    public class AnimatorKeyVal {
        public string key; // animation
        public string val; // animation trigger
    }
}