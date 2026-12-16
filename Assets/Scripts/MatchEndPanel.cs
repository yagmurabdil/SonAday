using System.Collections;
using UnityEngine;
using TMPro;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Maç bittiğinde sonuç panelini gösterir: kazanınca "Sözleşme tamamlandı",
    /// kaybedince "Öldün". Panel butonları PauseMenu'deki Restart ve GoToMainMenu
    /// fonksiyonlarına bağlanır.
    /// </summary>
    public class MatchEndPanel : MonoBehaviour
    {
        public RoundManager roundManager;

        [Header("Panel")]
        public GameObject panel;
        public TMP_Text titleText;
        public TMP_Text subtitleText;
        public TMP_Text scoreText;

        [Header("Renkler")]
        public Color winColor = new Color(0.3f, 0.9f, 0.4f);
        public Color loseColor = new Color(0.9f, 0.2f, 0.25f);

        [Tooltip("Son tur sonucunun görünmesi için panelden önce beklenecek süre (saniye)")]
        public float showDelay = 1.5f;

        private void Start()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            roundManager.MatchEnded += OnMatchEnded;
        }

        private void OnDisable()
        {
            roundManager.MatchEnded -= OnMatchEnded;
        }

        private void OnMatchEnded(bool playerWon)
        {
            StartCoroutine(Show(playerWon));
        }

        private IEnumerator Show(bool playerWon)
        {
            yield return new WaitForSeconds(showDelay);

            titleText.text = MatchTexts.Title(playerWon);
            titleText.color = playerWon ? winColor : loseColor;
            subtitleText.text = MatchTexts.Subtitle(playerWon);
            scoreText.text = MatchTexts.FinalScore(roundManager.Match.PlayerSets, roundManager.Match.RobotSets);
            panel.SetActive(true);
        }
    }
}