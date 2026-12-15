using System;

namespace SonAday.Core
{
    /// <summary>
    /// Ön eğitim oturumunun planı: kaç tur oynanacağını ve ilerlemeyi tutar.
    /// Unity'den bağımsızdır, bu yüzden test edilebilir.
    /// </summary>
    public sealed class TrainingPlan
    {
        public int TargetRounds { get; }
        public int RoundsDone { get; private set; }
        public int BotWins { get; private set; }
        public int RobotWins { get; private set; }

        public bool IsComplete => RoundsDone >= TargetRounds;
        public float Progress => (float)RoundsDone / TargetRounds;

        public TrainingPlan(int targetRounds)
        {
            if (targetRounds <= 0)
                throw new ArgumentException("Tur sayısı pozitif olmalı.", nameof(targetRounds));
            TargetRounds = targetRounds;
        }

        /// <summary>Biten bir turu kaydeder. Plan tamamlandıysa yok sayılır.</summary>
        public void RegisterRound(bool robotWon)
        {
            if (IsComplete) return;
            RoundsDone++;
            if (robotWon) RobotWins++;
            else BotWins++;
        }

        /// <summary>Robotun kazandığı turların oranı (0-1).</summary>
        public float RobotWinRate => RoundsDone == 0 ? 0f : (float)RobotWins / RoundsDone;
    }
}