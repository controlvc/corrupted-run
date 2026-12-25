using UnityEngine;

namespace CorruptedRun
{
    /// <summary>
    /// Параметри балансу та формули з архітектурного проєкту (підрозділ 2.2).
    /// Усі числа зібрано в одному місці, щоб їх було легко звірити зі звітом.
    /// </summary>
    public static class Balance
    {
        // --- Персонаж ---
        public const int BasePixels = 150;
        public const float BigThreshold = 0.6f;     // SizeRatio > 0,6  - пробиває файрволи
        public const float MediumThreshold = 0.45f; // межа між x2 та x3
        public const float SmallThreshold = 0.3f;   // SizeRatio < 0,3  - проходить у щілини
        public const float LaneSwitchBase = 0.25f;  // t0, с
        public const int BonusForExtraPixel = 50;   // уламок, коли пікселів уже 150

        // --- Траса ---
        public const float LaneWidth = 3f;
        public const float StartSpeed = 12f;        // v0, м/с
        public const float MaxSpeed = 26f;          // vmax, м/с
        public const float Acceleration = 0.2f;     // м/с за секунду
        public const float ViewDistance = 50f;      // далі об'єкти ховає "місто"
        public const float DespawnZ = -10f;
        public const float ZoneLength = 400f;       // довжина однієї зони комп'ютера, м
        public const int PointsPerMeter = 10;

        /// <summary>Множник очок за табл. 2.2.</summary>
        public static int Multiplier(float ratio)
        {
            if (ratio > BigThreshold) return 1;
            if (ratio > MediumThreshold) return 2;
            if (ratio >= SmallThreshold) return 3;
            return 5;
        }

        /// <summary>t = t0 * (0,5 + 0,5 * SizeRatio)</summary>
        public static float LaneSwitchTime(float ratio)
        {
            return LaneSwitchBase * (0.5f + 0.5f * ratio);
        }

        /// <summary>h / h0 = 0,2 + 0,8 * SizeRatio</summary>
        public static float HitboxScale(float ratio)
        {
            return 0.2f + 0.8f * ratio;
        }

        /// <summary>
        /// N = round(D * (1 + 0,5 * (v - v0) / (vmax - v0))).
        /// Половини округлюються вниз, щоб "Черв'як" забирав 17-25 пікселів, як у табл. 2.3.
        /// </summary>
        public static int Damage(int baseDamage, float speed)
        {
            float k = Mathf.Clamp01((speed - StartSpeed) / (MaxSpeed - StartSpeed));
            return Mathf.CeilToInt(baseDamage * (1f + 0.5f * k) - 0.5f);
        }

        public static float LaneX(int lane)
        {
            return (lane - 1) * LaneWidth;
        }
    }
}
