using UnityEngine;

namespace SonAday
{
    /// <summary>
    /// Mermi. Fighter tarafından fırlatılır; karşı savaşçıya çarparsa hasar verir,
    /// duvar veya bloğa çarparsa yok olur.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        public float lifetime = 3f;

        private Fighter owner;
        private float damage;
        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        }

        public void Launch(Fighter shooter, Vector2 velocity, float bulletDamage)
        {
            owner = shooter;
            damage = bulletDamage;
            rb.linearVelocity = velocity;
            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.isTrigger) return; // başka mermiler vb.

            var fighter = other.GetComponentInParent<Fighter>();
            if (fighter != null)
            {
                if (fighter == owner) return;      // kendini vurmasın
                if (fighter.IsDashing) return;     // dash ile kaçtıysa içinden geçer
                fighter.TakeDamage(damage, owner);
            }
            Destroy(gameObject); // savaşçıya, duvara veya bloğa çarptı
        }
    }
}