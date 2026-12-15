using System;

namespace SonAday.Core
{
    /// <summary>
    /// Giriş (sözleşme) sahnesindeki metinlerin sırasını tutar.
    /// Unity'den bağımsızdır, bu yüzden test edilebilir.
    /// </summary>
    public sealed class DialogueSequence
    {
        private readonly string[] lines;

        public int Index { get; private set; }
        public int Count => lines.Length;
        public string Current => lines[Index];
        public bool IsLast => Index == lines.Length - 1;

        public DialogueSequence(string[] lines)
        {
            if (lines == null || lines.Length == 0)
                throw new ArgumentException("En az bir satır gerekli.", nameof(lines));
            this.lines = lines;
        }

        /// <summary>Sonraki satıra geçer. Son satırdaysa false döner ve yerinde kalır.</summary>
        public bool Next()
        {
            if (IsLast) return false;
            Index++;
            return true;
        }

        public void Reset() => Index = 0;
    }

    /// <summary>Daktilo efekti: geçen süreye göre kaç harfin görüneceğini hesaplar.</summary>
    public static class Typewriter
    {
        public static int VisibleChars(float elapsed, float charsPerSecond, int length)
        {
            if (length <= 0) return 0;
            if (charsPerSecond <= 0f) return length;
            int count = (int)(elapsed * charsPerSecond);
            if (count < 0) return 0;
            return count > length ? length : count;
        }
    }
}