using System;
using System.Threading.Tasks;
using DG.Tweening;
using Systems.SceneManagement;
using TMPro;
using UnityEngine;

namespace View.GameUI {
    public class GameTitleView : MonoBehaviour {

        [SerializeField] private TMP_Text titleText;
        [SerializeField] private int titleDisplayTime = 1000;

        private const float FadeInDuration = 3f;
        
        private void Start() {
            Render();
        }

        private void Render() {
            titleText.alpha = 0;
            titleText.DOFade(1, FadeInDuration).SetEase(Ease.InOutSine).OnComplete(() => _ = OnGameTitleComplete());
            
            // Play sfx for title screen
        }

        private async Task OnGameTitleComplete() {
            await Task.Delay(titleDisplayTime); 
            GlobalSceneManager.LoadScene(SceneType.MainScene);
        }
    }
}