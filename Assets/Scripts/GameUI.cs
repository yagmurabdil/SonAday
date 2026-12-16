using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Oyun ekranı: can çubukları, set ve tur skoru, tur sonucu ve robotun yapay zekâ bilgisi.
    /// Yapay zekâ paneli robotun rastgele karar oranının zamanla düştüğünü gösterir.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        [Header("Bağlantılar")]
        public Fighter player;
        public Fighter robot;
        public RobotBrain robotBrain;
        public RoundManager roundManager;

        [Header("Arayüz")]
        public Slider playerHealthBar;
        public Slider robotHealthBar;
        public TMP_Text scoreText;
        public TMP_Text resultText;
        public TMP_Text aiInfoText;

        private void Start()
        {
            resultText.text = "";
            roundManager.RoundEnded += OnRoundEnded;
        }

        private void OnDestroy()
        {
            if (roundManager != null) roundManager.RoundEnded -= OnRoundEnded;
        }

        private void OnRoundEnded(bool playerWon, MatchEvent result) =>
            resultText.text = MatchTexts.RoundResult(playerWon, result);

        private void Update()
        {
            playerHealthBar.value = player.Health.Normalized;
            robotHealthBar.value = robot.Health.Normalized;
            scoreText.text = MatchTexts.Scoreboard(roundManager.Match);
            if (!roundManager.RoundOver) resultText.text = "";

            var agent = robotBrain.Agent;
            if (agent == null) return;
            aiInfoText.text =
                "Robot yapay zekâsı: " + HudFormatter.ModeName(GameSettings.Mode == ModelMode.OnEgitimli) + "\n" +
                "Rastgele karar oranı: " + HudFormatter.Percent(agent.Epsilon) + "\n" +
                "Toplam karar: " + agent.Steps + "\n" +
                "Son karar: " + robotBrain.LastDecision + (robotBrain.LastDecisionRandom ? " (rastgele)" : " (öğrenilmiş)");
        }
    }
}