using UnityEngine;
using SonAday.Core;

namespace SonAday
{
    /// <summary>Oyunun hangi yapay zekâ modeliyle başlatıldığı (ana menüde seçilir).</summary>
    public enum ModelMode
    {
        Egitimsiz,
        OnEgitimli
    }

    /// <summary>Sahneler arasında taşınan oyun ayarları.</summary>
    public static class GameSettings
    {
        public static ModelMode Mode = ModelMode.Egitimsiz;
    }

    /// <summary>
    /// Robot modelinin kaydedilmesi ve yüklenmesi.
    /// - Ön eğitimli model: Assets/Resources/robot_onegitimli.txt (oyunla gelir, oyun sırasında ASLA üzerine yazılmaz)
    /// - Oynarken öğrenilenler her mod için ayrı PlayerPrefs anahtarına kaydedilir.
    /// Böylece eğitimsiz modla oynamak ön eğitimli modeli bozmaz.
    /// </summary>
    public static class ModelStore
    {
        public const string PretrainedResource = "robot_onegitimli";

        private static string Key(ModelMode mode) =>
            mode == ModelMode.Egitimsiz ? "sonaday_model_egitimsiz" : "sonaday_model_onegitimli";

        public static QAgent NewAgent() => new QAgent(StateEncoder.StateCount, RobotActions.Count);

        public static bool HasPretrained => LoadPretrained() != null;

        /// <summary>Oyunla gelen ön eğitimli modelin yeni bir kopyası (yoksa null).</summary>
        public static QAgent LoadPretrained()
        {
            var asset = Resources.Load<TextAsset>(PretrainedResource);
            var agent = asset != null ? QAgent.Deserialize(asset.text) : null;
            if (agent != null) agent.Epsilon = Mathf.Max(agent.Epsilon, 0.1f); // biraz keşif payı
            return agent;
        }

        /// <summary>Kayıtlı modeli yükler; yoksa moda uygun başlangıç modelini oluşturur.</summary>
        public static QAgent Load(ModelMode mode)
        {
            var saved = QAgent.Deserialize(PlayerPrefs.GetString(Key(mode), ""));
            if (saved != null) return saved;
            if (mode == ModelMode.OnEgitimli)
            {
                var pretrained = LoadPretrained();
                if (pretrained != null) return pretrained;
            }
            return NewAgent();
        }

        public static void Save(ModelMode mode, QAgent agent)
        {
            if (agent == null) return;
            PlayerPrefs.SetString(Key(mode), agent.Serialize());
            PlayerPrefs.Save();
        }

        /// <summary>Yeni oyun: o modun kayıtlı ilerlemesini siler.</summary>
        public static void ResetProgress(ModelMode mode)
        {
            PlayerPrefs.DeleteKey(Key(mode));
            PlayerPrefs.Save();
        }

#if UNITY_EDITOR
        /// <summary>Editörde eğitilen modeli "ön eğitimli model" dosyası olarak projeye yazar.</summary>
        public static void ExportPretrained(QAgent agent)
        {
            string dir = System.IO.Path.Combine(Application.dataPath, "Resources");
            System.IO.Directory.CreateDirectory(dir);
            string path = System.IO.Path.Combine(dir, PretrainedResource + ".txt");
            System.IO.File.WriteAllText(path, agent.Serialize());
            UnityEditor.AssetDatabase.Refresh();
            Debug.Log("Ön eğitimli model kaydedildi: " + path);
        }
#endif
    }
}