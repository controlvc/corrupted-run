using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Збереження п'яти найкращих результатів і налаштування звуку (PlayerPrefs).</summary>
    public static class SaveSystem
    {
        public const int TableSize = 5;
        private const string RecordKey = "CorruptedRun.Record.";
        private const string MutedKey = "CorruptedRun.Muted";

        public static int LoadRecord()
        {
            return PlayerPrefs.GetInt(RecordKey + 0, 0);
        }

        public static int[] LoadTable()
        {
            int[] table = new int[TableSize];
            for (int i = 0; i < TableSize; i++) table[i] = PlayerPrefs.GetInt(RecordKey + i, 0);
            return table;
        }

        /// <summary>Вставляє результат у таблицю рекордів за спаданням.</summary>
        public static void SaveRecord(int score)
        {
            int[] table = LoadTable();
            for (int i = 0; i < TableSize; i++)
            {
                if (score <= table[i]) continue;
                int next = table[i];
                table[i] = score;
                score = next;
            }
            for (int i = 0; i < TableSize; i++) PlayerPrefs.SetInt(RecordKey + i, table[i]);
            PlayerPrefs.Save();
        }

        public static bool LoadMuted()
        {
            return PlayerPrefs.GetInt(MutedKey, 0) == 1;
        }

        public static void SaveMuted(bool muted)
        {
            PlayerPrefs.SetInt(MutedKey, muted ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
