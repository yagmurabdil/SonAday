using System;
using NUnit.Framework;
using SonAday.Core;

namespace SonAday.Tests
{
    /// <summary>Sözleşme giriş sahnesi metin akışı testleri.</summary>
    public class DialogueTests
    {
        [Test]
        public void Diyalog_IlkSatirdanBaslar()
        {
            var d = new DialogueSequence(new[] { "a", "b", "c" });
            Assert.AreEqual(0, d.Index);
            Assert.AreEqual("a", d.Current);
            Assert.IsFalse(d.IsLast);
        }

        [Test]
        public void Next_SiradakiSatiraGecer()
        {
            var d = new DialogueSequence(new[] { "a", "b" });
            Assert.IsTrue(d.Next());
            Assert.AreEqual("b", d.Current);
            Assert.IsTrue(d.IsLast);
        }

        [Test]
        public void Next_SonSatirdaIlerlemez()
        {
            var d = new DialogueSequence(new[] { "a", "b" });
            d.Next();
            Assert.IsFalse(d.Next());
            Assert.AreEqual("b", d.Current);
        }

        [Test]
        public void BosDiyalog_HataVerir()
        {
            Assert.Throws<ArgumentException>(() => new DialogueSequence(new string[0]));
        }

        [Test]
        public void Daktilo_SureyeGoreHarfGosterir()
        {
            Assert.AreEqual(0, Typewriter.VisibleChars(0f, 40f, 100));
            Assert.AreEqual(20, Typewriter.VisibleChars(0.5f, 40f, 100));
        }

        [Test]
        public void Daktilo_MetinUzunlugunuAsmaz()
        {
            Assert.AreEqual(10, Typewriter.VisibleChars(5f, 40f, 10));
        }
    }
}