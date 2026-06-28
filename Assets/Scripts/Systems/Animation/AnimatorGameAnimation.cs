using System;
using System.Collections.Generic;
using UnityEngine;

namespace DoofusEscape.Systems.Animation {

    public class AnimatorSettings<T> : AnimationSettings where T:Enum{
        public Dictionary<string, T> AnimationMap;
        public Animator Animator;
        public string defaultAnimation = "";
        
        public AnimatorSettings(Dictionary<string, T> map, Animator animator, string defaultAnim) {
            AnimationMap = map;
            Animator = animator;
            defaultAnimation = defaultAnim;
        }
    }

    public class AnimatorGameAnimation<T> : IGameAnimation<AnimatorSettings<T>> where T : Enum {
        private AnimatorSettings<T> _animatorSettings;
        private Dictionary<string, T> _availableAnimations = new();
        private Animator _animator;

        private string _currentAnimationKey;
        private bool _isPaused;

        // Cache animator hashes for performance
        private readonly Dictionary<string, int> _triggerHashes = new();

        public void SetAnimation(AnimatorSettings<T> animationSettings) {
            _animatorSettings = animationSettings;
            _availableAnimations = animationSettings.AnimationMap;
            _animator = animationSettings.Animator;

            _triggerHashes.Clear();
            foreach (var key in _availableAnimations.Keys) {
                _triggerHashes[key] = Animator.StringToHash(key);
            }
        }

        public void Reset() {
            if (_animator == null) return;

            _isPaused = false;

            if (!string.IsNullOrEmpty(_animatorSettings.defaultAnimation) &&
                _availableAnimations.ContainsKey(_animatorSettings.defaultAnimation)) {
                ForcePlay(_animatorSettings.defaultAnimation);
            } else {
                Debug.LogWarning("Default animation not set or not found.");
            }
        }

        public void Play(string animationKey) {
            if (_animator == null) {
                Debug.LogWarning("Animator not set.");
                return;
            }

            if (!_availableAnimations.ContainsKey(animationKey)) {
                Debug.LogWarning($"Animation key '{animationKey}' not found.");
                return;
            }
            
            if (_currentAnimationKey == animationKey && !_isPaused) {
                return;
            }

            _isPaused = false;
            
            ForcePlay(animationKey);
        }

        private void ForcePlay(string animationKey) {
            ResetAllTriggers();

            int triggerHash = _triggerHashes[animationKey];

            try {
                _animator.SetTrigger(triggerHash);
                _currentAnimationKey = animationKey;
            } catch (Exception e) {
                Debug.LogException(e);
            }
        }

        private void ResetAllTriggers() {
            foreach (var kvp in _triggerHashes) {
                _animator.ResetTrigger(kvp.Value);
            }
        }

        public void Pause() {
            if (_animator == null || _isPaused) return;

            _animator.speed = 0f;
            _isPaused = true;
        }

        public void Resume() {
            if (_animator == null || !_isPaused) return;

            _animator.speed = 1f;
            _isPaused = false;
        }

        // Optional: Call this if you want to check completion for non-looping animations
        public bool IsCurrentAnimationFinished() {
            if (_animator == null || string.IsNullOrEmpty(_currentAnimationKey))
                return true;

            var stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

            // normalizedTime >= 1 means finished (for non-looping)
            return stateInfo.normalizedTime >= 1f && !stateInfo.loop;
        }
    }
}