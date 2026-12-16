using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Ön eğitimli modeli üretmek için kullanılan kural tabanlı eğitim botu.
    /// Oyuncunun yerine geçer, oyunu hızlandırır ve robotun ona karşı
    /// belirlenen tur sayısı kadar öğrenmesini sağlar. Eğitim bitince
    /// robotun modeli Resources/robot_onegitimli.txt olarak kaydedilir.
    /// Not: Bu bot yapay zekâ değildir; yalnızca robota rakip olur.
    /// Sadece Unity editöründe çalışır, oyunun build'inde kendini kapatır.
    /// </summary>
    public class TrainingBot : MonoBehaviour
    {
        [Header("Bağlantılar")]
        public Fighter player;
        public Fighter robot;
        public RobotBrain robotBrain;
        public RoundManager roundManager;
        [Tooltip("Eğitim boyunca kapatılacak oyuncu kontrolü")]
        public PlayerController playerController;

        [Header("Eğitim")]
        [Tooltip("Robotun oynayacağı tur sayısı")]
        public int targetRounds = 150;
        [Tooltip("Oyun hızı çarpanı (eğitimi kısaltır)")]
        [Range(1f, 10f)] public float speed = 6f;
        [Tooltip("Eğitim bitince modeli ön eğitimli olarak kaydet")]
        public bool exportWhenDone = true;

        [Header("Bot Davranışı")]
        [Tooltip("Botun robotla korumaya çalıştığı mesafe")]
        public float preferredDistance = 3.5f;
        [Tooltip("Bu mesafenin altında yumruk atar")]
        public float punchDistance = 1.3f;
        [Tooltip("Botun karar verme aralığı (saniye)")]
        public float actionInterval = 0.15f;
        [Range(0f, 1f)] public float fireChance = 0.6f;
        [Range(0f, 1f)] public float dashChance = 0.08f;
        [Tooltip("Sağa/sola kayma yönünü ortalama kaç saniyede bir değiştirir")]
        public float strafeSwitchTime = 1.5f;

        public TrainingPlan Plan { get; private set; }

        private float strafeSign = 1f;
        private float nextStrafeSwitch;
        private float nextAction;

        private void Awake()
        {
            // Eğitim yalnızca editörde yapılır; build'de bot devre dışıdır.
            if (!Application.isEditor)
            {
                enabled = false;
                return;
            }
            Plan = new TrainingPlan(targetRounds);
        }

        private void OnEnable()
        {
            if (Plan == null) return;
            if (playerController != null) playerController.enabled = false;
            roundManager.RoundEnded += OnRoundEnded;
            Debug.Log($"Eğitim başladı: {targetRounds} tur, {speed}x hız.");
        }

        private void OnDisable()
        {
            if (Plan == null) return;
            roundManager.RoundEnded -= OnRoundEnded;
            if (playerController != null) playerController.enabled = true;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            // Duraklatma menüsü açıksa (timeScale 0) hızı ezme.
            if (Plan.IsComplete || Time.timeScale == 0f) return;
            Time.timeScale = speed;

            if (player.IsDead || robot.IsDead)
            {
                player.Move(Vector2.zero);
                return;
            }

            Vector2 toRobot = robot.transform.position - player.transform.position;
            float distance = toRobot.magnitude;
            Vector2 dir = distance > 0.001f ? toRobot / distance : Vector2.right;

            player.AimAt(robot.transform.position);
            player.Move(ChooseMove(dir, distance));

            if (Time.time >= nextAction)
            {
                nextAction = Time.time + actionInterval;
                ChooseAction(distance);
            }
        }

        /// <summary>Tercih edilen mesafeyi korurken sağa/sola kayarak hareket eder.</summary>
        private Vector2 ChooseMove(Vector2 dir, float distance)
        {
            if (Time.time >= nextStrafeSwitch)
            {
                strafeSign = Random.value < 0.5f ? -1f : 1f;
                nextStrafeSwitch = Time.time + strafeSwitchTime * Random.Range(0.5f, 1.5f);
            }

            Vector2 radial = Vector2.zero;
            if (distance > preferredDistance + 0.5f) radial = dir;
            else if (distance < preferredDistance - 0.5f) radial = -dir;

            Vector2 strafe = new Vector2(-dir.y, dir.x) * strafeSign;
            return (radial + strafe).normalized;
        }

        /// <summary>Yakındaysa yumruk, uzaktaysa belirli olasılıkla ateş; arada bir dash.</summary>
        private void ChooseAction(float distance)
        {
            if (Random.value < dashChance) player.TryUse(ActionType.Dash);

            if (distance < punchDistance) player.TryUse(ActionType.Yumruk);
            else if (Random.value < fireChance) player.TryUse(ActionType.Ates);
        }

        private void OnRoundEnded(bool playerWon, MatchEvent result)
        {
            Plan.RegisterRound(!playerWon);

            if (Plan.RoundsDone % 10 == 0)
                Debug.Log($"Eğitim: {Plan.RoundsDone}/{Plan.TargetRounds} tur · " +
                          $"robot kazanma oranı %{Mathf.RoundToInt(Plan.RobotWinRate * 100f)} · " +
                          $"rastgele karar %{Mathf.RoundToInt(robotBrain.Agent.Epsilon * 100f)}");

            if (Plan.IsComplete) Finish();
        }

        private void Finish()
        {
            Time.timeScale = 1f;
            Debug.Log("Eğitim tamamlandı.");
#if UNITY_EDITOR
            if (exportWhenDone) ModelStore.ExportPretrained(robotBrain.Agent);
#endif
            enabled = false;
        }
    }
}