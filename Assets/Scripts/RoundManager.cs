using System;
using System.Collections;
using UnityEngine;

namespace SonAday
{
    /// <summary>
    /// Turları yönetir: biri ölünce turu bitirir, robota kazanma/kaybetme ödülünü verir,
    /// kısa bir bekleme sonrası ikisini de başlangıç noktalarına döndürüp yeni turu başlatır.
    /// Robot her turda öğrenmeye devam eder.
    /// </summary>
    public class RoundManager : MonoBehaviour
    {
        public Fighter player;
        public Fighter robot;
        public RobotBrain robotBrain;
        [Tooltip("Tur bittikten sonra yeni tura kadar beklenecek süre (saniye)")]
        public float restartDelay = 2f;

        public int Round { get; private set; } = 1;
        public int PlayerWins { get; private set; }
        public int RobotWins { get; private set; }
        public bool RoundOver { get; private set; }

        /// <summary>Tur bitince çağrılır (true = oyuncu kazandı)</summary>
        public event Action<bool> RoundEnded;

        private Vector2 playerStart, robotStart;

        private void Start()
        {
            playerStart = player.transform.position;
            robotStart = robot.transform.position;
            player.Died += OnFighterDied;
            robot.Died += OnFighterDied;
        }

        private void OnDestroy()
        {
            if (player != null) player.Died -= OnFighterDied;
            if (robot != null) robot.Died -= OnFighterDied;
        }

        private void OnFighterDied(Fighter dead)
        {
            if (RoundOver) return;
            RoundOver = true;

            bool playerWon = dead == robot;
            if (playerWon) PlayerWins++;
            else RobotWins++;

            robotBrain.EndRound(!playerWon);
            RoundEnded?.Invoke(playerWon);
            StartCoroutine(StartNextRound());
        }

        private IEnumerator StartNextRound()
        {
            yield return new WaitForSeconds(restartDelay);
            player.Respawn(playerStart);
            robot.Respawn(robotStart);
            Round++;
            RoundOver = false;
        }
    }
}