using System;
using System.Globalization;
using System.Text;

namespace SonAday.Core
{
    /// <summary>
    /// Robotun yapay zekâ modeli: kendi yazdığımız tablo tabanlı Q-Learning (pekiştirmeli öğrenme).
    ///
    /// - Q tablosu: her (durum, aksiyon) çifti için "bu durumda bu aksiyon ne kadar iyi" puanı.
    /// - Karar: epsilon olasılıkla rastgele aksiyon (keşif), aksi halde en yüksek puanlı aksiyon.
    /// - Öğrenme: Q(s,a) = Q(s,a) + alfa * (ödül + gama * max Q(s',.) - Q(s,a))
    ///
    /// Eğitimsiz model epsilon = 1 ile başlar, yani ilk kararları tamamen rastgeledir.
    /// Her karardan sonra epsilon azalır ve robot öğrendiklerini kullanmaya başlar.
    /// Bu sınıfta hiçbir oyun kuralı yoktur; Unity'den bağımsızdır ve CI'da test edilir.
    /// </summary>
    public sealed class QAgent
    {
        private const string FormatTag = "QAGENT1";

        public int StateCount { get; }
        public int ActionCount { get; }
        public float Alpha { get; set; } = 0.15f;       // öğrenme hızı
        public float Gamma { get; set; } = 0.9f;        // geleceğe verilen önem
        public float Epsilon { get; set; } = 1f;        // rastgele karar oranı
        public float EpsilonMin { get; set; } = 0.05f;
        public float EpsilonDecay { get; set; } = 0.997f;
        public long Steps { get; private set; }         // toplam karar sayısı
        public bool LastChoiceWasRandom { get; private set; }

        private readonly float[] q;
        private readonly Random rng;

        public QAgent(int stateCount, int actionCount, int seed = 0)
        {
            if (stateCount <= 0) throw new ArgumentOutOfRangeException(nameof(stateCount));
            if (actionCount <= 0) throw new ArgumentOutOfRangeException(nameof(actionCount));
            StateCount = stateCount;
            ActionCount = actionCount;
            q = new float[stateCount * actionCount];
            rng = seed == 0 ? new Random() : new Random(seed);
        }

        public float GetQ(int state, int action) => q[Index(state, action)];
        public void SetQ(int state, int action, float value) => q[Index(state, action)] = value;

        private int Index(int state, int action)
        {
            if (state < 0 || state >= StateCount) throw new ArgumentOutOfRangeException(nameof(state));
            if (action < 0 || action >= ActionCount) throw new ArgumentOutOfRangeException(nameof(action));
            return state * ActionCount + action;
        }

        private static bool IsValid(bool[] mask, int action) => mask == null || (action < mask.Length && mask[action]);

        /// <summary>
        /// Aksiyon seçer. mask: o an kullanılabilen aksiyonlar (bekleme süresindeki aksiyon = false).
        /// Mask bir karar kuralı değildir; sadece yapılamayacak aksiyonu dışarıda bırakır, seçimi model yapar.
        /// </summary>
        public int SelectAction(int state, bool[] mask = null)
        {
            Steps++;
            int validCount = 0;
            for (int a = 0; a < ActionCount; a++) if (IsValid(mask, a)) validCount++;
            if (validCount == 0) { LastChoiceWasRandom = true; return 0; }

            int chosen = 0;
            if (rng.NextDouble() < Epsilon)
            {
                LastChoiceWasRandom = true;
                int pick = rng.Next(validCount);
                for (int a = 0; a < ActionCount; a++)
                {
                    if (!IsValid(mask, a)) continue;
                    if (pick == 0) { chosen = a; break; }
                    pick--;
                }
            }
            else
            {
                LastChoiceWasRandom = false;
                chosen = BestAction(state, mask);
            }

            Epsilon = Math.Max(EpsilonMin, Epsilon * EpsilonDecay);
            return chosen;
        }

        /// <summary>En yüksek puanlı geçerli aksiyon (eşitlikte rastgele biri).</summary>
        public int BestAction(int state, bool[] mask = null)
        {
            float best = float.NegativeInfinity;
            int bestAction = -1, ties = 0;
            for (int a = 0; a < ActionCount; a++)
            {
                if (!IsValid(mask, a)) continue;
                float v = q[Index(state, a)];
                if (v > best + 1e-6f) { best = v; bestAction = a; ties = 1; }
                else if (Math.Abs(v - best) <= 1e-6f && rng.Next(++ties) == 0) bestAction = a;
            }
            return bestAction < 0 ? 0 : bestAction;
        }

        public float MaxQ(int state)
        {
            float best = float.NegativeInfinity;
            for (int a = 0; a < ActionCount; a++) best = Math.Max(best, q[Index(state, a)]);
            return best;
        }

        /// <summary>Q-Learning güncellemesi. terminal: tur bitti (kazanma/kaybetme).</summary>
        public void Learn(int state, int action, float reward, int nextState, bool terminal)
        {
            int i = Index(state, action);
            float target = terminal ? reward : reward + Gamma * MaxQ(nextState);
            q[i] += Alpha * (target - q[i]);
        }

        // ---------------- Kaydetme / yükleme ----------------

        public string Serialize()
        {
            var ci = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.Append(FormatTag).Append('|').Append(StateCount).Append('|').Append(ActionCount).Append('|')
              .Append(Epsilon.ToString("R", ci)).Append('|').Append(Steps).Append('|');
            for (int i = 0; i < q.Length; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(q[i].ToString("R", ci));
            }
            return sb.ToString();
        }

        /// <summary>Metinden modeli yükler; veri bozuksa null döner.</summary>
        public static QAgent Deserialize(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            try
            {
                var ci = CultureInfo.InvariantCulture;
                var parts = text.Trim().Split('|');
                if (parts.Length != 6 || parts[0] != FormatTag) return null;
                int states = int.Parse(parts[1], ci);
                int actions = int.Parse(parts[2], ci);
                var values = parts[5].Split(';');
                if (values.Length != states * actions) return null;
                var agent = new QAgent(states, actions) { Epsilon = float.Parse(parts[3], ci) };
                agent.Steps = long.Parse(parts[4], ci);
                for (int i = 0; i < values.Length; i++) agent.q[i] = float.Parse(values[i], ci);
                return agent;
            }
            catch (FormatException) { return null; }
            catch (OverflowException) { return null; }
            catch (ArgumentException) { return null; }
        }
    }
}