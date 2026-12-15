using System;
using NUnit.Framework;
using SonAday.Core;

namespace SonAday.Tests
{
    /// <summary>Ön eğitim planı testleri.</summary>
    public class TrainingTests
    {
        [Test]
        public void Plan_SifirIlerlemeIleBaslar()
        {
            var plan = new TrainingPlan(10);
            Assert.AreEqual(0, plan.RoundsDone);
            Assert.AreEqual(0f, plan.Progress);
            Assert.IsFalse(plan.IsComplete);
        }

        [Test]
        public void RegisterRound_KazananiSayar()
        {
            var plan = new TrainingPlan(10);
            plan.RegisterRound(true);
            plan.RegisterRound(false);
            plan.RegisterRound(true);
            Assert.AreEqual(3, plan.RoundsDone);
            Assert.AreEqual(2, plan.RobotWins);
            Assert.AreEqual(1, plan.BotWins);
        }

        [Test]
        public void Plan_HedefTurdaTamamlanir()
        {
            var plan = new TrainingPlan(2);
            plan.RegisterRound(true);
            plan.RegisterRound(false);
            Assert.IsTrue(plan.IsComplete);
            Assert.AreEqual(1f, plan.Progress);
        }

        [Test]
        public void TamamlananPlan_FazlaTurSaymaz()
        {
            var plan = new TrainingPlan(1);
            plan.RegisterRound(true);
            plan.RegisterRound(true);
            Assert.AreEqual(1, plan.RoundsDone);
        }

        [Test]
        public void KazanmaOrani_DogruHesaplanir()
        {
            var plan = new TrainingPlan(4);
            Assert.AreEqual(0f, plan.RobotWinRate);
            plan.RegisterRound(true);
            plan.RegisterRound(false);
            Assert.AreEqual(0.5f, plan.RobotWinRate, 0.0001f);
        }

        [Test]
        public void GecersizTurSayisi_HataVerir()
        {
            Assert.Throws<ArgumentException>(() => new TrainingPlan(0));
        }
    }
}