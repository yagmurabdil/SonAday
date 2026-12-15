using NUnit.Framework;
using SonAday.Core;

namespace SonAday.Tests
{
    public class HealthTests
    {
        [Test]
        public void YeniCan_MaksimumdanBaslar()
        {
            var h = new Health(100f);
            Assert.AreEqual(100f, h.Current);
            Assert.IsFalse(h.IsDead);
        }

        [Test]
        public void Hasar_CaniAzaltir()
        {
            var h = new Health(100f);
            h.TakeDamage(30f);
            Assert.AreEqual(70f, h.Current);
        }

        [Test]
        public void Can_SifirinAltinaInmez_VeOlur()
        {
            var h = new Health(50f);
            float applied = h.TakeDamage(80f);
            Assert.AreEqual(50f, applied);
            Assert.AreEqual(0f, h.Current);
            Assert.IsTrue(h.IsDead);
        }

        [Test]
        public void Iyilesme_MaksimumuGecmez()
        {
            var h = new Health(100f);
            h.TakeDamage(10f);
            h.Heal(50f);
            Assert.AreEqual(100f, h.Current);
        }

        [Test]
        public void OluKarakter_HasarAlmazVeIyilesmez()
        {
            var h = new Health(10f);
            h.TakeDamage(10f);
            Assert.AreEqual(0f, h.TakeDamage(5f));
            h.Heal(5f);
            Assert.AreEqual(0f, h.Current);
        }
    }
}
