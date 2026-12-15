using System;
using System.Linq;
using NUnit.Framework;
using SonAday.Core;

namespace SonAday.Tests
{
    /// <summary>Aksiyonlar ve bekleme süresi sayacı testleri.</summary>
    public class ActionTests
    {
        [Test]
        public void UcBenzersizAksiyonVar()
        {
            var values = Enum.GetValues(typeof(ActionType)).Cast<ActionType>().ToArray();
            Assert.AreEqual(3, values.Length);
            Assert.AreEqual(3, values.Distinct().Count());
        }

        [Test]
        public void YeniSayac_HemenHazir()
        {
            var t = new CooldownTimer(1f);
            Assert.IsTrue(t.IsReady(0f));
            Assert.AreEqual(0f, t.Remaining(0f));
        }

        [Test]
        public void Kullaninca_SureDolanaKadarHazirDegil()
        {
            var t = new CooldownTimer(1f);
            Assert.IsTrue(t.TryUse(5f));
            Assert.IsFalse(t.IsReady(5.5f));
            Assert.IsFalse(t.TryUse(5.5f));
            Assert.AreEqual(0.5f, t.Remaining(5.5f), 0.0001f);
        }

        [Test]
        public void SureDolunca_TekrarKullanilabilir()
        {
            var t = new CooldownTimer(1f);
            t.TryUse(5f);
            Assert.IsTrue(t.IsReady(6f));
            Assert.IsTrue(t.TryUse(6f));
        }

        [Test]
        public void Reset_SayaciSifirlar()
        {
            var t = new CooldownTimer(10f);
            t.TryUse(0f);
            t.Reset();
            Assert.IsTrue(t.IsReady(0.1f));
        }

        [Test]
        public void NegatifSure_HataVerir()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CooldownTimer(-1f));
        }
    }
}