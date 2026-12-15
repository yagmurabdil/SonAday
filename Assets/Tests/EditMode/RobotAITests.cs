using System.Collections.Generic;
using NUnit.Framework;
using SonAday.Core;

namespace SonAday.Tests
{
    /// <summary>Robotun yapay zekâ modeli (Q-Learning) testleri.</summary>
    public class RobotAITests
    {
        [Test]
        public void EgitimsizModel_RastgeleBaslar()
        {
            var agent = new QAgent(4, 5, seed: 42);
            Assert.AreEqual(1f, agent.Epsilon);
            var seen = new bool[5];
            for (int i = 0; i < 300; i++)
            {
                agent.Epsilon = 1f;
                seen[agent.SelectAction(0)] = true;
            }
            foreach (bool s in seen) Assert.IsTrue(s, "Rastgele modda her aksiyon seçilebilmeli");
        }

        [Test]
        public void Maske_KullanilamayanAksiyonuSecmez()
        {
            var agent = new QAgent(2, 4, seed: 1);
            var mask = new[] { true, false, true, false };
            for (int i = 0; i < 500; i++)
            {
                int a = agent.SelectAction(1, mask);
                Assert.IsTrue(a == 0 || a == 2);
            }
        }

        [Test]
        public void Epsilon_AzalirAmaMinimumunAltinaInmez()
        {
            var agent = new QAgent(1, 2, seed: 3) { EpsilonDecay = 0.5f, EpsilonMin = 0.1f };
            for (int i = 0; i < 20; i++) agent.SelectAction(0);
            Assert.AreEqual(0.1f, agent.Epsilon, 1e-6f);
        }

        [Test]
        public void Ogrenme_QDegeriniOduleYaklastirir()
        {
            var agent = new QAgent(2, 2, seed: 4) { Alpha = 0.5f };
            agent.Learn(0, 1, 10f, 1, terminal: true);
            Assert.AreEqual(5f, agent.GetQ(0, 1), 1e-5f);
        }

        [Test]
        public void Model_ZamanlaDahaIyiAksiyonuOgrenir()
        {
            // Aksiyon 2 her zaman ödül, diğerleri ceza veriyor
            var agent = new QAgent(1, 4, seed: 6);
            for (int i = 0; i < 3000; i++)
            {
                int a = agent.SelectAction(0);
                agent.Learn(0, a, a == 2 ? 1f : -1f, 0, terminal: true);
            }
            Assert.Less(agent.Epsilon, 0.2f);
            Assert.AreEqual(2, agent.BestAction(0));
        }

        [Test]
        public void KaydetYukle_TabloyuKorur()
        {
            var agent = new QAgent(3, 2, seed: 7) { Epsilon = 0.33f };
            agent.SetQ(2, 1, -1.25f);
            var copy = QAgent.Deserialize(agent.Serialize());
            Assert.IsNotNull(copy);
            Assert.AreEqual(0.33f, copy.Epsilon, 1e-6f);
            Assert.AreEqual(-1.25f, copy.GetQ(2, 1), 1e-6f);
        }

        [Test]
        public void BozukVeri_NullDoner()
        {
            Assert.IsNull(QAgent.Deserialize(null));
            Assert.IsNull(QAgent.Deserialize("bozuk"));
            Assert.IsNull(QAgent.Deserialize("QAGENT1|2|2|0.5|0|1;2;3"));
        }

        [Test]
        public void Robot_UcBenzersizAksiyonSecebilir()
        {
            Assert.AreEqual(7, RobotActions.Count);
            var actions = new HashSet<ActionType>();
            for (int a = 0; a < RobotActions.Count; a++)
                if (!RobotActions.IsMove(a)) actions.Add(RobotActions.ToActionType(a));
            Assert.AreEqual(3, actions.Count);
        }

        [Test]
        public void DurumKodlayici_64FarkliGecerliDurumUretir()
        {
            var seen = new HashSet<int>();
            foreach (float d in new[] { 0.5f, 2f, 5f, 10f })
            foreach (bool los in new[] { false, true })
            foreach (bool threat in new[] { false, true })
            foreach (float hp in new[] { 0.2f, 0.9f })
            foreach (float opp in new[] { 0.1f, 1f })
            {
                int s = StateEncoder.Encode(d, los, threat, hp, opp);
                Assert.GreaterOrEqual(s, 0);
                Assert.Less(s, StateEncoder.StateCount);
                seen.Add(s);
            }
            Assert.AreEqual(StateEncoder.StateCount, seen.Count);
        }

        [Test]
        public void Oduller_HasarVermekIyiAlmakKotu()
        {
            Assert.Greater(Rewards.ForDamage(10f, 0f), 0f);
            Assert.Less(Rewards.ForDamage(0f, 10f), 0f);
            Assert.Greater(Rewards.Win, 0f);
            Assert.Less(Rewards.Loss, 0f);
        }
    }
}