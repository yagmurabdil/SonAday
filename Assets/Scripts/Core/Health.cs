using System;

namespace SonAday.Core
{
    /// <summary>Oyuncu ve robotun can sistemi. Unity'den bağımsız, bu yüzden CI'da test edilebilir.</summary>
    public sealed class Health
    {
        public float Max { get; }
        public float Current { get; private set; }
        public bool IsDead => Current <= 0f;
        public float Normalized => Current / Max;

        public Health(float max)
        {
            if (max <= 0f) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = max;
        }

        /// <summary>Hasar uygular, gerçekten düşülen miktarı döner.</summary>
        public float TakeDamage(float amount)
        {
            if (amount <= 0f || IsDead) return 0f;
            float applied = Math.Min(amount, Current);
            Current -= applied;
            return applied;
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || IsDead) return;
            Current = Math.Min(Max, Current + amount);
        }

        public void Reset() => Current = Max;
    }
}
