using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Bir dövüşçünün (oyuncu ya da robot) aksiyon ses efektlerini çalar.
    /// Fighter'ın olaylarını dinler; oynanış koduna dokunmaz.
    /// </summary>
    [RequireComponent(typeof(Fighter))]
    [RequireComponent(typeof(AudioSource))]
    public class FighterAudio : MonoBehaviour
    {
        [Header("Aksiyon Sesleri")]
        public AudioClip punchClip;
        public AudioClip fireClip;
        public AudioClip dashClip;

        [Header("Durum Sesleri")]
        public AudioClip hurtClip;
        public AudioClip deathClip;

        [Header("Ayarlar")]
        [Tooltip("Ses efektlerinin genel seviyesi.")]
        [Range(0f, 1f)] public float volume = 0.8f;
        [Tooltip("Aynı sesin tekrarında tınıyı hafifçe değiştirir.")]
        [Range(0f, 0.3f)] public float pitchVariation = 0.1f;

        private Fighter fighter;
        private AudioSource source;

        private void Awake()
        {
            fighter = GetComponent<Fighter>();
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
        }

        private void OnEnable()
        {
            fighter.ActionUsed += OnActionUsed;
            fighter.Damaged += OnDamaged;
            fighter.Died += OnDied;
        }

        private void OnDisable()
        {
            fighter.ActionUsed -= OnActionUsed;
            fighter.Damaged -= OnDamaged;
            fighter.Died -= OnDied;
        }

        private void OnActionUsed(ActionType action)
        {
            switch (action)
            {
                case ActionType.Yumruk: Play(punchClip); break;
                case ActionType.Ates: Play(fireClip); break;
                case ActionType.Dash: Play(dashClip); break;
            }
        }

        private void OnDamaged(float amount, Fighter attacker)
        {
            Play(hurtClip);
        }

        private void OnDied(Fighter deadFighter)
        {
            Play(deathClip);
        }

        /// <summary>Verilen sesi rastgele küçük bir ton farkıyla bir kez çalar.</summary>
        private void Play(AudioClip clip)
        {
            if (clip == null) return;
            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            source.PlayOneShot(clip, volume);
        }
    }
}