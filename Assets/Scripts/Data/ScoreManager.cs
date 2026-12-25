using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Очки, множник за табл. 2.2 і статистика забігу.</summary>
    public class ScoreManager : MonoBehaviour
    {
        private float score;
        private float distance;
        private int multiplier = 1;
        private int maxMultiplier = 1;

        public int Score { get { return Mathf.FloorToInt(score); } }
        public int Multiplier { get { return multiplier; } }
        public float Distance { get { return distance; } }

        public void ResetRun()
        {
            score = 0f;
            distance = 0f;
            multiplier = 1;
            maxMultiplier = 1;
        }

        public void AddDistance(float d)
        {
            distance += d;
            score += d * Balance.PointsPerMeter * multiplier;
        }

        public void AddBonus(int points)
        {
            score += points;
        }

        public void UpdateMultiplier(float ratio)
        {
            if (ratio <= 0f) return; // забіг завершується, множник не змінюється
            multiplier = Balance.Multiplier(ratio);
            maxMultiplier = Mathf.Max(maxMultiplier, multiplier);
        }

        public RunStats GetStats()
        {
            return new RunStats
            {
                Score = Score,
                Distance = Mathf.FloorToInt(distance),
                MaxMultiplier = maxMultiplier,
                Record = SaveSystem.LoadRecord()
            };
        }

        /// <summary>Формує статистику й перезаписує рекорд, якщо його побито.</summary>
        public RunStats FinishRun()
        {
            RunStats stats = GetStats();
            stats.IsNewRecord = stats.Score > stats.Record;
            SaveSystem.SaveRecord(stats.Score);
            stats.Record = SaveSystem.LoadRecord();
            return stats;
        }
    }
}
