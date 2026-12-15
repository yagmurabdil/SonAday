namespace SonAday.Core
{
    /// <summary>Robotun hareket kararları (dönüşüm işlevleri).</summary>
    public enum RobotMove
    {
        Yaklas = 0,
        Uzaklas = 1,
        SolaKay = 2,
        SagaKay = 3
    }

    /// <summary>
    /// Robotun modelinin seçebileceği tüm aksiyonlar:
    /// 0-3 hareket (Yaklaş, Uzaklaş, Sola kay, Sağa kay), 4-6 benzersiz aksiyonlar (Yumruk, Ateş, Dash).
    /// </summary>
    public static class RobotActions
    {
        public const int MoveCount = 4;
        public const int Count = MoveCount + 3;

        public static bool IsMove(int action) => action < MoveCount;

        public static ActionType ToActionType(int action) => (ActionType)(action - MoveCount);

        public static string Name(int action)
        {
            switch (action)
            {
                case 0: return "Yaklaş";
                case 1: return "Uzaklaş";
                case 2: return "Sola kay";
                case 3: return "Sağa kay";
                case 4: return "Yumruk";
                case 5: return "Ateş";
                default: return "Dash";
            }
        }
    }

    /// <summary>
    /// Robotun "gördüğü" dünyayı tek bir durum numarasına çevirir (Q tablosunun satırı).
    /// Özellikler: rakibe mesafe (4 aralık), görüş hattı açık mı, tehdit var mı,
    /// robotun canı düşük mü, can üstünlüğü robotta mı. Toplam 4*2*2*2*2 = 64 durum.
    /// </summary>
    public static class StateEncoder
    {
        public const int StateCount = 64;

        public static int DistanceBucket(float distance)
        {
            if (distance < 1.5f) return 0;   // yumruk mesafesi
            if (distance < 3.5f) return 1;   // yakın
            if (distance < 7f) return 2;     // orta
            return 3;                        // uzak
        }

        public static int Encode(float distance, bool lineOfSight, bool underThreat, float selfHealth01, float opponentHealth01)
        {
            int s = DistanceBucket(distance);
            s = s * 2 + (lineOfSight ? 1 : 0);
            s = s * 2 + (underThreat ? 1 : 0);
            s = s * 2 + (selfHealth01 < 0.35f ? 1 : 0);
            s = s * 2 + (selfHealth01 >= opponentHealth01 ? 1 : 0);
            return s;
        }
    }

    /// <summary>Robotun öğrenmesi için ödül ve cezalar.</summary>
    public static class Rewards
    {
        public const float Win = 10f;
        public const float Loss = -10f;
        public const float StepPenalty = -0.01f;  // oyalanmasın diye küçük ceza
        public const float DamageScale = 0.1f;    // 10 hasar = 1 puan

        public static float ForDamage(float dealt, float taken) => (dealt - taken) * DamageScale;
    }
}