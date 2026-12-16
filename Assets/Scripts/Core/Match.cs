using System;

namespace SonAday.Core
{
    /// <summary>Bir tur bittiğinde maçta ne olduğunu belirtir.</summary>
    public enum MatchEvent
    {
        RoundEnded, // Sadece tur bitti, set devam ediyor
        SetEnded,   // Tur seti de bitirdi, maç devam ediyor
        MatchEnded  // Tur maçı bitirdi
    }

    /// <summary>
    /// Setli maç sistemi: her seti belirli sayıda turu ilk kazanan alır,
    /// maçı da belirli sayıda seti ilk kazanan alır (tenis gibi).
    /// Unity'den bağımsızdır, bu yüzden test edilebilir.
    /// </summary>
    public sealed class MatchState
    {
        public int RoundsToWinSet { get; }
        public int SetsToWinMatch { get; }

        /// <summary>Oynanan setin numarası (1'den başlar).</summary>
        public int SetNumber { get; private set; } = 1;

        /// <summary>İçinde bulunulan sette kazanılan turlar.</summary>
        public int PlayerRounds { get; private set; }
        public int RobotRounds { get; private set; }

        /// <summary>Set içinde oynanan turun numarası (1'den başlar).</summary>
        public int RoundInSet => PlayerRounds + RobotRounds + 1;

        /// <summary>Kazanılan setler.</summary>
        public int PlayerSets { get; private set; }
        public int RobotSets { get; private set; }

        public bool IsOver => PlayerSets >= SetsToWinMatch || RobotSets >= SetsToWinMatch;
        public bool PlayerWonMatch => PlayerSets >= SetsToWinMatch;

        public MatchState(int roundsToWinSet, int setsToWinMatch)
        {
            if (roundsToWinSet <= 0)
                throw new ArgumentException("Set için gereken tur sayısı pozitif olmalı.", nameof(roundsToWinSet));
            if (setsToWinMatch <= 0)
                throw new ArgumentException("Maç için gereken set sayısı pozitif olmalı.", nameof(setsToWinMatch));
            RoundsToWinSet = roundsToWinSet;
            SetsToWinMatch = setsToWinMatch;
        }

        /// <summary>
        /// Biten turu kaydeder ve bunun sonucunu döner. Set biterse tur skoru sıfırlanır.
        /// Maç bittikten sonra yeni tur sayılmaz.
        /// </summary>
        public MatchEvent RegisterRound(bool playerWon)
        {
            if (IsOver) return MatchEvent.MatchEnded;

            if (playerWon) PlayerRounds++;
            else RobotRounds++;

            bool setOver = PlayerRounds >= RoundsToWinSet || RobotRounds >= RoundsToWinSet;
            if (!setOver) return MatchEvent.RoundEnded;

            if (playerWon) PlayerSets++;
            else RobotSets++;
            PlayerRounds = 0;
            RobotRounds = 0;

            if (IsOver) return MatchEvent.MatchEnded;
            SetNumber++;
            return MatchEvent.SetEnded;
        }

        public void Reset()
        {
            SetNumber = 1;
            PlayerRounds = RobotRounds = 0;
            PlayerSets = RobotSets = 0;
        }
    }

    /// <summary>Maçla ilgili ekranda gösterilen metinler.</summary>
    public static class MatchTexts
    {
        /// <summary>Üstteki skor satırı.</summary>
        public static string Scoreboard(MatchState m) =>
            $"Set {m.SetNumber} · Tur {m.RoundInSet}   |   Sen {m.PlayerRounds} - {m.RobotRounds} Robot   |   Setler: {m.PlayerSets} - {m.RobotSets}";

        /// <summary>Tur sonunda ekranın ortasında çıkan yazı.</summary>
        public static string RoundResult(bool playerWon, MatchEvent e)
        {
            if (e == MatchEvent.SetEnded || e == MatchEvent.MatchEnded)
                return playerWon ? "SETİ KAZANDIN!" : "SETİ ROBOT ALDI";
            return playerWon ? "KAZANDIN!" : "ROBOT KAZANDI";
        }

        public static string Title(bool playerWon) =>
            playerWon ? "SÖZLEŞME TAMAMLANDI" : "ÖLDÜN";

        public static string Subtitle(bool playerWon) =>
            playerWon
                ? "Androidi yendin. Ödül hesabına yatırıldı."
                : "Madde 7: Şirket, eğitim sırasında yaşanan ölümlerden sorumlu tutulamaz.";

        public static string FinalScore(int playerSets, int robotSets) =>
            $"Setler: Sen {playerSets} - {robotSets} Android";
    }
}