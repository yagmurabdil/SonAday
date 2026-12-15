using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>
    /// Robotun beyni. Tüm kararları Q-Learning modeli (QAgent) verir. Her karar anında:
    ///   1) Gözlem: dünyayı bir durum numarasına çevirir (StateEncoder)
    ///   2) Öğrenme: önceki kararın sonucundaki ödülle modeli günceller
    ///   3) Karar: model bir hareket veya aksiyon seçer
    ///   4) Uygulama: seçilen kararı Fighter üzerinde çalıştırır
    /// Burada "yakınsa yumruk at" gibi HİÇBİR kural yoktur; robot ne yapacağını deneyerek öğrenir.
    /// </summary>
    [RequireComponent(typeof(Fighter))]
    public class RobotBrain : MonoBehaviour
    {
        [Tooltip("Robotun rakibi (Oyuncu)")]
        public Fighter target;
        [Tooltip("Kaç saniyede bir karar verir")]
        public float decisionInterval = 0.2f;
        [Tooltip("Oynandıkça öğrenmeye devam etsin mi")]
        public bool learning = true;

        public QAgent Agent { get; private set; }
        public string LastDecision { get; private set; } = "-";
        public bool LastDecisionRandom { get; private set; }

        private Fighter self;
        private float nextDecisionTime;
        private int lastState = -1;
        private int lastAction = -1;
        private float pendingReward;
        private RobotMove currentMove = RobotMove.Yaklas;
        private float targetLastActionTime = -99f;

        private void Awake()
        {
            self = GetComponent<Fighter>();
            Agent = ModelStore.Load(GameSettings.Mode);
        }

        private void OnEnable()
        {
            self.Damaged += OnSelfDamaged;
            if (target != null)
            {
                target.Damaged += OnTargetDamaged;
                target.ActionUsed += OnTargetAction;
            }
        }

        private void OnDisable()
        {
            self.Damaged -= OnSelfDamaged;
            if (target != null)
            {
                target.Damaged -= OnTargetDamaged;
                target.ActionUsed -= OnTargetAction;
            }
            SaveModel();
        }

        // Ödüller: hasar almak ceza, rakibe hasar vermek ödül
        private void OnSelfDamaged(float amount, Fighter attacker) => pendingReward += Rewards.ForDamage(0f, amount);

        private void OnTargetDamaged(float amount, Fighter attacker)
        {
            if (attacker == self) pendingReward += Rewards.ForDamage(amount, 0f);
        }

        private void OnTargetAction(ActionType action) => targetLastActionTime = Time.time;

        private void Update()
        {
            if (target == null || self.IsDead || target.IsDead || Time.timeScale == 0f)
            {
                self.Move(Vector2.zero);
                return;
            }

            self.AimAt(target.transform.position);
            self.Move(MoveDirection());

            if (Time.time >= nextDecisionTime)
            {
                nextDecisionTime = Time.time + decisionInterval;
                Decide();
            }
        }

        /// <summary>Dünyayı durum numarasına çevirir.</summary>
        private int Observe()
        {
            Vector2 me = transform.position;
            Vector2 enemy = target.transform.position;
            bool lineOfSight = HasLineOfSight(me, enemy);
            bool underThreat = Time.time - targetLastActionTime < 0.5f;
            return StateEncoder.Encode(Vector2.Distance(me, enemy), lineOfSight, underThreat,
                self.Health.Normalized, target.Health.Normalized);
        }

        private void Decide()
        {
            int state = Observe();

            // Önceki kararın sonucunu öğren
            if (lastState >= 0 && learning)
                Agent.Learn(lastState, lastAction, pendingReward + Rewards.StepPenalty, state, false);
            pendingReward = 0f;

            // Bekleme süresindeki aksiyonlar seçilemez (maske)
            var mask = new bool[RobotActions.Count];
            for (int a = 0; a < RobotActions.Count; a++)
                mask[a] = RobotActions.IsMove(a) || self.IsReady(RobotActions.ToActionType(a));

            int action = Agent.SelectAction(state, mask);
            LastDecisionRandom = Agent.LastChoiceWasRandom;
            Execute(action);
            lastState = state;
            lastAction = action;
        }

        private void Execute(int action)
        {
            if (RobotActions.IsMove(action)) currentMove = (RobotMove)action;
            else self.TryUse(RobotActions.ToActionType(action));
            LastDecision = RobotActions.Name(action);
        }

        /// <summary>Seçilen hareket kararını rakibe göre bir yöne çevirir.</summary>
        private Vector2 MoveDirection()
        {
            Vector2 toTarget = (Vector2)target.transform.position - (Vector2)transform.position;
            Vector2 dir = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector2.right;
            Vector2 side = new Vector2(-dir.y, dir.x);
            switch (currentMove)
            {
                case RobotMove.Yaklas: return toTarget.magnitude > 0.8f ? dir : Vector2.zero;
                case RobotMove.Uzaklas: return -dir;
                case RobotMove.SolaKay: return side;
                default: return -side;
            }
        }

        /// <summary>Arada duvar veya blok var mı?</summary>
        private bool HasLineOfSight(Vector2 from, Vector2 to)
        {
            Vector2 d = to - from;
            foreach (var hit in Physics2D.RaycastAll(from, d.normalized, d.magnitude))
            {
                if (hit.collider.isTrigger) continue;
                if (hit.collider.GetComponentInParent<Fighter>() != null) continue;
                return false;
            }
            return true;
        }

        /// <summary>Tur bitince son kararı kazanma/kaybetme ödülüyle öğrenir ve modeli kaydeder.</summary>
        public void EndRound(bool robotWon)
        {
            if (lastState >= 0 && learning)
                Agent.Learn(lastState, lastAction, pendingReward + (robotWon ? Rewards.Win : Rewards.Loss), lastState, true);
            lastState = -1;
            pendingReward = 0f;
            SaveModel();
        }

        public void SaveModel()
        {
            if (Agent != null) ModelStore.Save(GameSettings.Mode, Agent);
        }

#if UNITY_EDITOR
        /// <summary>Inspector'da RobotBrain'in ⋮ menüsünden çağrılır.</summary>
        [ContextMenu("Modeli ön eğitimli olarak kaydet")]
        private void ExportPretrained() => ModelStore.ExportPretrained(Agent);
#endif
    }
}