namespace DoofusEscape.Systems.Animation {
    public interface IGameAnimation<T> where T : AnimationSettings {
        public void SetAnimation(T animationSettings);
        public void Reset();
        public void Play(string animationKey);
        public void Pause();
        public void Resume();
    }

    public interface AnimationSettings {}
}