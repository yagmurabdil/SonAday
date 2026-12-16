using System;
using NUnit.Framework;
using SonAday.Core;

namespace SonAday.Tests
{
    /// <summary>Setli maç sistemi ve maç ekranı metinleri testleri.</summary>
    public class MatchTests
    {
        [Test]
        public void Mac_IlkSettenSifirSkorlaBaslar()
        {
            var m = new MatchState(2, 2);
            Assert.AreEqual(1, m.SetNumber);
            Assert.AreEqual(0, m.PlayerRounds);
            Assert.AreEqual(0, m.PlayerSets);
            Assert.IsFalse(m.IsOver);
        }

        [Test]
        public void IkiTurKazanan_SetiAlir()
        {
            var m = new MatchState(2, 2);
            Assert.AreEqual(MatchEvent.RoundEnded, m.RegisterRound(true));
            Assert.AreEqual(MatchEvent.SetEnded, m.RegisterRound(true));
            Assert.AreEqual(1, m.PlayerSets);
            Assert.AreEqual(2, m.SetNumber);
        }

        [Test]
        public void SetBitince_TurSkoruSifirlanir()
        {
            var m = new MatchState(2, 2);
            m.RegisterRound(false);
            m.RegisterRound(true);
            m.RegisterRound(false);
            Assert.AreEqual(0, m.PlayerRounds);
            Assert.AreEqual(0, m.RobotRounds);
            Assert.AreEqual(1, m.RobotSets);
        }

        [Test]
        public void IkiSetKazanan_MaciAlir()
        {
            var m = new MatchState(2, 2);
            m.RegisterRound(true); m.RegisterRound(true);   // Set 1: oyuncu
            m.RegisterRound(false); m.RegisterRound(false); // Set 2: robot
            m.RegisterRound(true);
            Assert.AreEqual(MatchEvent.MatchEnded, m.RegisterRound(true)); // Set 3: oyuncu
            Assert.IsTrue(m.IsOver);
            Assert.IsTrue(m.PlayerWonMatch);
            Assert.AreEqual(2, m.PlayerSets);
            Assert.AreEqual(1, m.RobotSets);
        }

        [Test]
        public void Mac_EnFazlaDokuzTurSurer()
        {
            var m = new MatchState(2, 2);
            int rounds = 0;
            bool[] pattern = { true, false, false, true, true, false, false, true, false };
            foreach (bool playerWon in pattern)
            {
                rounds++;
                if (m.RegisterRound(playerWon) == MatchEvent.MatchEnded) break;
            }
            Assert.IsTrue(m.IsOver);
            Assert.LessOrEqual(rounds, 9);
        }

        [Test]
        public void BitenMac_YeniTurSaymaz()
        {
            var m = new MatchState(1, 1);
            m.RegisterRound(false);
            Assert.AreEqual(MatchEvent.MatchEnded, m.RegisterRound(true));
            Assert.AreEqual(0, m.PlayerSets);
            Assert.AreEqual(1, m.RobotSets);
        }

        [Test]
        public void Reset_HerSeyiSifirlar()
        {
            var m = new MatchState(2, 2);
            m.RegisterRound(true); m.RegisterRound(true); m.RegisterRound(false);
            m.Reset();
            Assert.AreEqual(1, m.SetNumber);
            Assert.AreEqual(0, m.RobotRounds);
            Assert.AreEqual(0, m.PlayerSets);
        }

        [Test]
        public void GecersizAyar_HataVerir()
        {
            Assert.Throws<ArgumentException>(() => new MatchState(0, 2));
            Assert.Throws<ArgumentException>(() => new MatchState(2, 0));
        }

        [Test]
        public void SkorSatiri_SetVeTuruGosterir()
        {
            var m = new MatchState(2, 2);
            m.RegisterRound(true); m.RegisterRound(true); m.RegisterRound(false);
            Assert.AreEqual("Set 2 · Tur 2   |   Sen 0 - 1 Robot   |   Setler: 1 - 0", MatchTexts.Scoreboard(m));
        }

        [Test]
        public void TurNumarasi_SetIcindeIlerler()
        {
            var m = new MatchState(2, 2);
            Assert.AreEqual(1, m.RoundInSet);
            m.RegisterRound(false);
            Assert.AreEqual(2, m.RoundInSet);
            m.RegisterRound(false); // set biter
            Assert.AreEqual(1, m.RoundInSet);
        }

        [Test]
        public void TurSonucuYazisi_SetBitinceDegisir()
        {
            Assert.AreEqual("KAZANDIN!", MatchTexts.RoundResult(true, MatchEvent.RoundEnded));
            Assert.AreEqual("SETİ KAZANDIN!", MatchTexts.RoundResult(true, MatchEvent.SetEnded));
            Assert.AreEqual("SETİ ROBOT ALDI", MatchTexts.RoundResult(false, MatchEvent.MatchEnded));
        }

        [Test]
        public void MacSonuMetinleri_SonucaGoreDegisir()
        {
            Assert.AreEqual("SÖZLEŞME TAMAMLANDI", MatchTexts.Title(true));
            Assert.AreEqual("ÖLDÜN", MatchTexts.Title(false));
            StringAssert.Contains("Madde 7", MatchTexts.Subtitle(false));
            Assert.AreEqual("Setler: Sen 2 - 1 Android", MatchTexts.FinalScore(2, 1));
        }
    }
}