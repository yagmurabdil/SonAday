using System;
using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Oyuncu ve robotun ortak savaşçı sınıfı: can, hareket ve nişan.
    /// Kimin kontrol ettiğini bilmez; PlayerController veya RobotBrain onu yönetir.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Fighter : MonoBehaviour
    {
        [Header("Ayarlar")]
        public float maxHealth = 100f;
        public float moveSpeed = 5f;
        [Tooltip("Nişan yönüne dönen alt obje (Nisan)")]
        public Transform aimPivot;

        public Health Health { get; private set; }
        public Vector2 AimDirection { get; private set; } = Vector2.right;
        public Vector2 MoveInput { get; private set; }
        public bool IsDead => Health.IsDead;

        /// <summary>(hasar miktarı, saldıran)</summary>
        public event Action<float, Fighter> Damaged;
        public event Action<Fighter> Died;

        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            Health = new Health(maxHealth);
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

        private void FixedUpdate()
        {
            rb.linearVelocity = IsDead ? Vector2.zero : MoveInput * moveSpeed;
        }

        public void TakeDamage(float amount, Fighter attacker)
        {
            if (IsDead) return;
            float applied = Health.TakeDamage(amount);
            if (applied <= 0f) return;
            Damaged?.Invoke(applied, attacker);
            if (Health.IsDead) Died?.Invoke(this);
        }
    }
}
