using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Arenadan önce gösterilen sözleşme sahnesi. Metinleri daktilo efektiyle
    /// sırayla yazar; son satırda "İmzala" butonu açılır ve oyun başlar.
    /// Tıklama veya Space: yazı bitmediyse tamamlar, bittiyse sonraki satıra geçer.
    /// </summary>
    public class IntroScene : MonoBehaviour
    {
        [Header("Bağlantılar")]
        public TMP_Text bodyText;
        public Button signButton;
        [Tooltip("\"Devam etmek için tıkla\" yazısı")]
        public GameObject continueHint;

        [Header("Ayarlar")]
        public string gameScene = "Game";
        [Tooltip("Saniyede yazılan harf sayısı")]
        public float charsPerSecond = 40f;

        [Header("Sözleşme Metni")]
        [TextArea(2, 4)]
        public string[] lines =
        {
            "Yıl 2087. Savaşlar artık insanlarla değil, androidlerle yapılıyor.",
            "Şirketimiz yeni muharebe androidini eğitecek son bir aday arıyor. O aday sensin.",
            "Ödül: ömrünün sonuna kadar yetecek kadar para.",
            "Android temel düzeyde eğitildi. Seninle dövüştükçe öğrenecek ve her hamleni hatırlayacak.",
            "Madde 7: Eğitim sırasında yaşanacak yaralanma ve ölümlerden şirket sorumlu tutulamaz.",
            "Sözleşmeyi imzalıyor musun?"
        };

        private DialogueSequence dialogue;
        private float elapsed;

        private void Start()
        {
            Time.timeScale = 1f;
            dialogue = new DialogueSequence(lines);
            signButton.gameObject.SetActive(false);
            ShowLine();
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            int length = dialogue.Current.Length;
            int visible = Typewriter.VisibleChars(elapsed, charsPerSecond, length);
            bodyText.maxVisibleCharacters = visible;

            bool lineDone = visible >= length;
            bool finished = lineDone && dialogue.IsLast;
            signButton.gameObject.SetActive(finished);
            if (continueHint != null) continueHint.SetActive(lineDone && !dialogue.IsLast);

            if (AdvancePressed())
            {
                if (!lineDone) elapsed = length / charsPerSecond; // Yazıyı hemen tamamla
                else if (dialogue.Next()) ShowLine();
            }
        }

        private void ShowLine()
        {
            elapsed = 0f;
            bodyText.text = dialogue.Current;
            bodyText.maxVisibleCharacters = 0;
        }

        private static bool AdvancePressed()
        {
            bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool key = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            return click || key;
        }

        /// <summary>"İmzala" butonunun OnClick'ine bağlanır.</summary>
        public void Sign()
        {
            SceneManager.LoadScene(gameScene);
        }
    }
}