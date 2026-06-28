using UnityEngine.SceneManagement;

namespace Systems.SceneManagement {
    public static class GlobalSceneManager {

        private static string MainScene = "MainScene";
        private static string OnboardingScene = "OnboardingScene";

        public static void LoadScene(SceneType scene) {
            var sceneToLoad = GetScene(scene);
            SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);
        }
        
        private static string GetScene(SceneType scene) {
            switch (scene) {
                case SceneType.MainScene:
                    return MainScene;
                case SceneType.OnboardingScene:
                    return OnboardingScene;
                default:
                    return MainScene;
            }
        }
        

    }
    
    public enum SceneType {
        MainScene,
        OnboardingScene,
    }
}