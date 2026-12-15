using System;
using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Oyuncu ve robotun ortak savaşçı sınıfı: can, hareket, nişan ve 3 aksiyon
    /// (Yumruk, Ateş, Dash). Kimin kontrol ettiğini bilmez; PlayerController veya
    /// RobotBrain sadece "şu aksiyonu kullan" der.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Fighter : MonoBehaviour
    {
        [Header("Genel")]
        public float maxHealth = 100f;
        public float moveSpeed = 5f;
        [Tooltip("Nişan yönüne dönen alt obje (SilahTutucu)")]
        public Transform aimPivot;

        [Header("Yumruk")]
        public float punchDamage = 12f;
        public float punchRange = 0.9f;
        public float punchRadius = 0.6f;
        public float punchCooldown = 0.5f;

        [Header("Ateş")]
        public Bullet bulletPrefab;
        [Tooltip("Merminin çıkacağı nokta (Silah)")]
        public Transform firePoint;
        public float bulletSpeed = 12f;
        public float bulletDamage = 8f;
        public float fireCooldown = 0.4f;

        [Header("Dash")]
        public float dashSpeed = 16f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 1.2f;

        public Health Health { get; private set; }
        public Vector2 AimDirection { get; private set; } = Vector2.right;
        public Vector2 MoveInput { get; private set; }
        public bool IsDead => Health.IsDead;
        public bool IsDashing => Time.time < dashEndTime;

        /// <summary>(hasar miktarı, saldıran)</summary>
        public event Action<float, Fighter> Damaged;
        public event Action<Fighter> Died;
        /// <summary>Bir aksiyon kullanıldığında (ses ve animasyon için)</summary>
        public event Action<ActionType> ActionUsed;

        private Rigidbody2D rb;
        private CooldownTimer punchTimer, fireTimer, dashTimer;
        private float dashEndTime;
        private Vector2 dashDirection;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            Health = new Health(maxHealth);
            punchTimer = new CooldownTimer(punchCooldown);
            fireTimer = new CooldownTimer(fireCooldown);
            dashTimer = new CooldownTimer(dashCooldown);
        }

        public void Move(Vector2 direction)
        {
            MoveInput = Vector2.ClampMagnitude(direction, 1f);
        }

        public void AimAt(Vector2 worldPoint)
        {
            Vector2 d = worldPoint - (Vector2)transform.position;
            if (d.sqrMagnitude < 0.0001f) return;
            AimDirection = d.normalized;
            if (aimPivot != null)
                aimPivot.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        // ---------------- Aksiyonlar ----------------

        private CooldownTimer TimerFor(ActionType action)
        {
            switch (action)
            {
                case ActionType.Yumruk: return punchTimer;
                case ActionType.Ates: return fireTimer;
                default: return dashTimer;
            }
        }

        /// <summary>Aksiyon şu an kullanılabilir mi? (ölü değil ve bekleme süresi dolmuş)</summary>
        public bool IsReady(ActionType action)
        {
            if (IsDead) return false;
            if (action == ActionType.Ates && bulletPrefab == null) return false;
            return TimerFor(action).IsReady(Time.time);
        }

        /// <summary>Aksiyonu kullanmayı dener. Kullanıldıysa true döner.</summary>
        public bool TryUse(ActionType action)
        {
            if (!IsReady(action)) return false;
            TimerFor(action).TryUse(Time.time);

            switch (action)
            {
                case ActionType.Yumruk: Punch(); break;
                case ActionType.Ates: Fire(); break;
                case ActionType.Dash: Dash(); break;
            }
            ActionUsed?.Invoke(action);
            return true;
        }

        private void Punch()
        {
            Vector2 center = (Vector2)transform.position + AimDirection * punchRange;
            foreach (var hit in Physics2D.OverlapCircleAll(center, punchRadius))
            {
                var other = hit.GetComponentInParent<Fighter>();
                if (other != null && other != this) other.TakeDamage(punchDamage, this);
            }
        }

        private void Fire()
        {
            Vector3 spawn = firePoint != null
                ? firePoint.position
                : transform.position + (Vector3)(AimDirection * 0.7f);
            Bullet bullet = Instantiate(bulletPrefab, spawn, Quaternion.identity);
            bullet.Launch(this, AimDirection * bulletSpeed, bulletDamage);
        }

        private void Dash()
        {
            dashDirection = MoveInput.sqrMagnitude > 0.01f ? MoveInput.normalized : AimDirection;
            dashEndTime = Time.time + dashDuration;
        }

        // ---------------- Fizik ve hasar ----------------

        private void FixedUpdate()
        {
            if (IsDead) rb.linearVelocity = Vector2.zero;
            else if (IsDashing) rb.linearVelocity = dashDirection * dashSpeed;
            else rb.linearVelocity = MoveInput * moveSpeed;
        }

        /// <summary>Hasar uygular. Dash sırasında hasar alınmaz.</summary>
        public void TakeDamage(float amount, Fighter attacker)
        {
            if (IsDead || IsDashing) return;
            float applied = Health.TakeDamage(amount);
            if (applied <= 0f) return;
            Damaged?.Invoke(applied, attacker);
            if (Health.IsDead) Died?.Invoke(this);
        }

        /// <summary>Yeni tur: canı doldurur, başlangıç noktasına ışınlar, bekleme sürelerini sıfırlar.</summary>
        public void Respawn(Vector2 position)
        {
            Health.Reset();
            transform.position = position;
            rb.linearVelocity = Vector2.zero;
            MoveInput = Vector2.zero;
            dashEndTime = 0f;
            punchTimer.Reset();
            fireTimer.Reset();
            dashTimer.Reset();
        }
        
        private void OnDrawGizmosSelected()
        {
            // Sahnede seçiliyken yumruğun menzilini sarı daire olarak gösterir
            Gizmos.color = Color.yellow;
            Vector2 dir = Application.isPlaying ? AimDirection : Vector2.right;
            Gizmos.DrawWireSphere((Vector2)transform.position + dir * punchRange, punchRadius);
        }
    }
}