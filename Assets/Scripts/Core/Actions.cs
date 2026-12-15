using System;

namespace SonAday.Core
{
    /// <summary>Oyuncunun ve robotun kullanabildiği 3 benzersiz aksiyon.</summary>
    public enum ActionType
    {
        Yumruk = 0,
        Ates = 1,
        Dash = 2
    }

    /// <summary>
    /// Bekleme süresi (cooldown) sayacı. Bir aksiyon kullanıldıktan sonra
    /// belirli bir süre tekrar kullanılamaz. Unity'den bağımsız, test edilebilir.
    /// </summary>
    public sealed class CooldownTimer
    {
        public float Duration { get; }
        private float readyAt = float.NegativeInfinity;

        public CooldownTimer(float duration)
        {
            if (duration < 0f) throw new ArgumentOutOfRangeException(nameof(duration));
            Duration = duration;
        }

        public bool IsReady(float now) => now >= readyAt;

        public float Remaining(float now) => Math.Max(0f, readyAt - now);

        /// <summary>Hazırsa kullanır ve true döner; bekleme süresindeyse false döner.</summary>
        public bool TryUse(float now)
        {
            if (!IsReady(now)) return false;
            readyAt = now + Duration;
            return true;
        }

        public void Reset() => readyAt = float.NegativeInfinity;
    }
}