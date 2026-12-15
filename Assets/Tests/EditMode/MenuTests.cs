using NUnit.Framework;
using SonAday.Core;

namespace SonAday.Tests
{
    /// <summary>Duraklatma menüsü ve oyun ekranı yazıları testleri.</summary>
    public class MenuTests
    {
        [Test]
        public void Oyun_DuraklatilmamisBaslar()
        {
            var pause = new PauseState();
            Assert.IsFalse(pause.IsPaused);
            Assert.AreEqual(1f, pause.TimeScale);
        }

        [Test]
        public void Duraklatinca_ZamanDurur()
        {
            var pause = new PauseState();
            pause.Pause();
            Assert.IsTrue(pause.IsPaused);
            Assert.AreEqual(0f, pause.TimeScale);
        }

        [Test]
        public void Esc_IkiKezBasilincaDevamEder()
        {
            var pause = new PauseState();
            Assert.IsTrue(pause.Toggle());
            Assert.IsFalse(pause.Toggle());
            Assert.AreEqual(1f, pause.TimeScale);
        }

        [Test]
        public void SkorYazisi_DogruBicimde()
        {
            Assert.AreEqual("Tur 3   |   Sen 2 - 1 Robot", HudFormatter.Score(3, 2, 1));
        }

        [Test]
        public void Yuzde_SinirlarIcindeYuvarlanir()
        {
            Assert.AreEqual("%42", HudFormatter.Percent(0.4213f));
            Assert.AreEqual("%100", HudFormatter.Percent(1.5f));
            Assert.AreEqual("%0", HudFormatter.Percent(-0.2f));
        }

        [Test]
        public void ModAdi_VeTurSonucu()
        {
            Assert.AreEqual("Ön eğitimli", HudFormatter.ModeName(true));
            Assert.AreEqual("Eğitimsiz", HudFormatter.ModeName(false));
            Assert.AreEqual("KAZANDIN!", HudFormatter.RoundResult(true));
        }
    }
}