using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Fighter'ın durumunu Animator parametrelerine aktarır.
    /// Animator Controller'da şu parametreler beklenir (olmayanlar atlanır):
    ///   Speed (Float), Punch / Fire / Dash / Hurt (Trigger), Dead (Bool)
    /// </summary>
    [RequireComponent(typeof(Fighter))]
    public class FighterAnimator : MonoBehaviour
    {
        [Tooltip("Karakter görselindeki Animator (genelde Gorsel alt objesinde).")]
        public Animator animator;

        [Tooltip("Hareket yönüne göre sağa/sola çevrilecek görsel.")]
        public SpriteRenderer body;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int PunchHash = Animator.StringToHash("Punch");
        private static readonly int FireHash = Animator.StringToHash("Fire");
        private static readonly int DashHash = Animator.StringToHash("Dash");
        private static readonly int HurtHash = Animator.StringToHash("Hurt");
        private static readonly int DeadHash = Animator.StringToHash("Dead");

        private Fighter fighter;
        private Rigidbody2D rb;

        private void Awake()
        {
            fighter = GetComponent<Fighter>();
            rb = GetComponent<Rigidbody2D>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void OnEnable()
        {
            fighter.ActionUsed += OnActionUsed;
            fighter.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            fighter.ActionUsed -= OnActionUsed;
            fighter.Damaged -= OnDamaged;
        }

        private void Update()
        {
            if (animator == null) return;

            Vector2 velocity = rb.linearVelocity;
            SetFloat(SpeedHash, velocity.magnitude);
            SetBool(DeadHash, fighter.IsDead);

            // Yatay harekete göre karakteri sağa ya da sola çevir.
            if (body != null && Mathf.Abs(velocity.x) > 0.05f)
                body.flipX = velocity.x < 0f;
        }

        private void OnActionUsed(ActionType action)
        {
            switch (action)
            {
                case ActionType.Yumruk: SetTrigger(PunchHash); break;
                case ActionType.Ates: SetTrigger(FireHash); break;
                case ActionType.Dash: SetTrigger(DashHash); break;
            }
        }

        private void OnDamaged(float amount, Fighter attacker)
        {
            if (!fighter.IsDead) SetTrigger(HurtHash);
        }

        // Controller'da parametre yoksa uyarı vermemek için önce varlığını kontrol eder.
        private bool HasParameter(int hash)
        {
            if (animator == null || animator.runtimeAnimatorController == null) return false;
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.nameHash == hash) return true;
            return false;
        }

        private void SetFloat(int hash, float value)
        {
            if (HasParameter(hash)) animator.SetFloat(hash, value);
        }

        private void SetBool(int hash, bool value)
        {
            if (HasParameter(hash)) animator.SetBool(hash, value);
        }

        private void SetTrigger(int hash)
        {
            if (HasParameter(hash)) animator.SetTrigger(hash);
        }
    }
}