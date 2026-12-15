using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Duraklatma menüsü. Esc ile açılıp kapanır; açıkken oyun zamanı durur.
    /// Butonlar: Devam Et, Yeniden Başlat, Ana Menü.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [Tooltip("Duraklatınca görünecek panel")]
        public GameObject pausePanel;
        public RobotBrain robotBrain;
        public string mainMenuScene = "MainMenu";

        private readonly PauseState state = new PauseState();

        private void Start()
        {
            Apply();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                state.Toggle();
                Apply();
            }
        }

        private void Apply()
        {
            Time.timeScale = state.TimeScale;
            pausePanel.SetActive(state.IsPaused);
        }

        // ----- Butonlar (Inspector'da OnClick ile bağlanır) -----

        public void Resume()
        {
            state.Resume();
            Apply();
        }

        public void Restart()
        {
            SaveAndUnpause();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMainMenu()
        {
            SaveAndUnpause();
            SceneManager.LoadScene(mainMenuScene);
        }

        private void SaveAndUnpause()
        {
            if (robotBrain != null) robotBrain.SaveModel();
            state.Resume();
            Time.timeScale = 1f;
        }
    }
}