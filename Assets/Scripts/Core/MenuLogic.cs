using System;

namespace SonAday.Core
{
    /// <summary>
    /// Duraklatma durumu. Unity'den bağımsız tutuldu ki test edilebilsin;
    /// PauseMenu bu sınıfa göre Time.timeScale'i ayarlar.
    /// </summary>
    public sealed class PauseState
    {
        public bool IsPaused { get; private set; }

        /// <summary>Oyun hızı: duraklatılmışsa 0 (her şey durur), değilse 1.</summary>
        public float TimeScale => IsPaused ? 0f : 1f;

        public void Pause() => IsPaused = true;
        public void Resume() => IsPaused = false;

        /// <summary>Esc tuşu: duraklatılmışsa devam ettirir, değilse duraklatır.</summary>
        public bool Toggle()
        {
            IsPaused = !IsPaused;
            return IsPaused;
        }
    }

    /// <summary>Oyun ekranında (HUD) gösterilen yazıları hazırlar.</summary>
    public static class HudFormatter
    {
        public static string Score(int round, int playerWins, int robotWins) =>
            "Tur " + round + "   |   Sen " + playerWins + " - " + robotWins + " Robot";

        /// <summary>0..1 arası oranı "%42" biçiminde yazar.</summary>
        public static string Percent(float value01)
        {
            int p = (int)Math.Round(Math.Max(0f, Math.Min(1f, value01)) * 100f);
            return "%" + p;
        }

        public static string ModeName(bool pretrained) => pretrained ? "Ön eğitimli" : "Eğitimsiz";

        public static string RoundResult(bool playerWon) => playerWon ? "KAZANDIN!" : "ROBOT KAZANDI";
    }
}