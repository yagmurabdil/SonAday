using System;
using System.Collections;
using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Turları, setleri ve maçı yönetir. Biri ölünce turu bitirir ve robota kazanma/kaybetme
    /// ödülünü verir. Her seti ilk 2 turu alan, maçı ilk 2 seti alan kazanır.
    /// Maç bitmediyse kısa bir bekleme sonrası ikisini de başlangıç noktalarına döndürür.
    /// Robot her turda öğrenmeye devam eder.
    /// </summary>
    public class RoundManager : MonoBehaviour
    {
        public Fighter player;
        public Fighter robot;
        public RobotBrain robotBrain;
        [Tooltip("Tur bittikten sonra yeni tura kadar beklenecek süre (saniye)")]
        public float restartDelay = 2f;

        [Header("Maç Kuralları")]
        [Tooltip("Bir seti kazanmak için gereken tur sayısı")]
        public int roundsToWinSet = 2;
        [Tooltip("Maçı kazanmak için gereken set sayısı")]
        public int setsToWinMatch = 2;

        /// <summary>Toplam oynanan tur sayısı.</summary>
        public int Round { get; private set; } = 1;
        public bool RoundOver { get; private set; }
        public MatchState Match { get; private set; }

        /// <summary>Tur bitince çağrılır: (oyuncu kazandı mı, turun maçtaki sonucu)</summary>
        public event Action<bool, MatchEvent> RoundEnded;

        /// <summary>Maç bitince çağrılır (true = oyuncu kazandı)</summary>
        public event Action<bool> MatchEnded;

        private Vector2 playerStart, robotStart;

        private void Awake()
        {
            Match = new MatchState(roundsToWinSet, setsToWinMatch);
        }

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
            MatchEvent result = Match.RegisterRound(playerWon);

            robotBrain.EndRound(!playerWon);
            RoundEnded?.Invoke(playerWon, result);

            if (result == MatchEvent.MatchEnded) MatchEnded?.Invoke(Match.PlayerWonMatch);
            else StartCoroutine(StartNextRound());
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