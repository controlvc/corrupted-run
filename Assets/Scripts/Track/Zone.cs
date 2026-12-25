using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Зона комп'ютера: власна палітра та ваги перешкод.</summary>
    public class Zone
    {
        public string Name;
        public Color Edge, Surface, City;
        public float Firewall, Gap, Worm, Block;

        public static readonly Zone[] All =
        {
            new Zone { Name = "ДОКУМЕНТИ", Edge = new Color32(0, 230, 255, 255), Surface = new Color32(19, 27, 52, 255),
                       City = Color.white, Firewall = 1.2f, Gap = 1f, Worm = 0.8f, Block = 1.6f },
            new Zone { Name = "ОПЕРАТИВНА ПАМ'ЯТЬ", Edge = new Color32(60, 255, 130, 255), Surface = new Color32(14, 34, 40, 255),
                       City = new Color(0.65f, 1f, 0.8f), Firewall = 0.9f, Gap = 1f, Worm = 1.8f, Block = 1.2f },
            new Zone { Name = "КОШИК", Edge = new Color32(255, 170, 40, 255), Surface = new Color32(38, 28, 36, 255),
                       City = new Color(1f, 0.8f, 0.65f), Firewall = 0.9f, Gap = 1.8f, Worm = 1f, Block = 1.5f },
            new Zone { Name = "BIOS", Edge = new Color32(255, 60, 200, 255), Surface = new Color32(34, 20, 56, 255),
                       City = new Color(1f, 0.7f, 1f), Firewall = 1.8f, Gap = 1.2f, Worm = 1.4f, Block = 1f }
        };

        public static int IndexAt(float distance)
        {
            return Mathf.FloorToInt(Mathf.Max(0f, distance) / Balance.ZoneLength) % All.Length;
        }
    }
}
