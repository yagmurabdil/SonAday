using UnityEngine;
using UnityEngine.InputSystem;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Oyuncu kontrolü: WASD hareket, fare nişan,
    /// Sol tık: Ateş, Sağ tık: Yumruk, Boşluk: Dash.
    /// </summary>
    [RequireComponent(typeof(Fighter))]
    public class PlayerController : MonoBehaviour
    {
        private Fighter fighter;
        private Camera cam;

        private void Awake()
        {
            fighter = GetComponent<Fighter>();
            cam = Camera.main;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null || fighter.IsDead) return;
            if (Time.timeScale == 0f) return; // oyun duraklatılmışsa

            Vector2 move = Vector2.zero;
            if (keyboard.wKey.isPressed) move.y += 1;
            if (keyboard.sKey.isPressed) move.y -= 1;
            if (keyboard.aKey.isPressed) move.x -= 1;
            if (keyboard.dKey.isPressed) move.x += 1;
            fighter.Move(move);

            Vector3 mousePos = mouse.position.ReadValue();
            mousePos.z = -cam.transform.position.z;
            fighter.AimAt(cam.ScreenToWorldPoint(mousePos));

            if (mouse.leftButton.isPressed) fighter.TryUse(ActionType.Ates);
            if (mouse.rightButton.wasPressedThisFrame) fighter.TryUse(ActionType.Yumruk);
            if (keyboard.spaceKey.wasPressedThisFrame) fighter.TryUse(ActionType.Dash);
        }
    }
}