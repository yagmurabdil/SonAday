using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace SonAday
{
    /// <summary>
    /// Ana menü. Oyuncu robotun hangi modelle başlayacağını seçer:
    /// - Ön eğitimli robot: oyunla gelen eğitilmiş modelle başlar
    /// - Eğitimsiz robot: sıfırdan, rastgele kararlarla başlar ve oynadıkça öğrenir
    /// İki seçenek de aynı model türünü (QAgent) kullanır.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        public string gameScene = "Game";
        public Button pretrainedButton;
        public TMP_Text infoText;

        private void Start()
        {
            Time.timeScale = 1f;
            bool hasPretrained = ModelStore.HasPretrained;
            pretrainedButton.interactable = hasPretrained;
            infoText.text = hasPretrained
                ? "Ön eğitimli robot daha önce eğitildi; eğitimsiz robot sıfırdan, rastgele başlar ve seninle dövüştükçe öğrenir."
                : "Ön eğitimli model henüz oluşturulmadı. Eğitimsiz robotla başlayabilirsin.";
        }

        public void StartPretrained() => StartGame(ModelMode.OnEgitimli);

        public void StartUntrained() => StartGame(ModelMode.Egitimsiz);

        private void StartGame(ModelMode mode)
        {
            GameSettings.Mode = mode;
            // Her yeni oyun seçilen modelin başlangıç halinden başlar.
            // Ön eğitimli dosya hiçbir zaman değiştirilmez.
            ModelStore.ResetProgress(mode);
            SceneManager.LoadScene(gameScene);
        }

        public void Quit()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}