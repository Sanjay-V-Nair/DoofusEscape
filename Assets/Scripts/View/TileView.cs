using Systems.Lightweight_DI;
using Systems.TimeSystem;
using UnityEngine;

namespace View {
    public class TileView : InjectableMonoBehaviour {
        [SerializeField] private Transform tile;
        [SerializeField] private CountDownTimer countDownTimer;
        
        //[Inject] private TileSpawner _tileSpawner; // Implement InjectableMonoBehaviour to use this
        
        protected override void OnInjectionComplete() {
            Debug.Log("TileView.OnInjectionComplete called Here!");
            
            // Now safe to use injected dependencies
            Render();
        }
        
        public void Render() {
            SetTileColor();
            SetTimer();
        }
        
        private void SetTileData() {
        }
        
        private void SetTimer() {
            countDownTimer.SetCountDown(new () {
                duration = 1000,
                onCompleteCallback = null,
            });
        }
        
        private void SetTileColor() {
        }
        
        public void OnDataUpdated() {
        }
    }
}