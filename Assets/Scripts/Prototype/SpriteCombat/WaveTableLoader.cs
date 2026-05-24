using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    public struct WaveRow
    {
        public string enemyId;
        public int    count;
        public float  spawnInterval;
    }

    public static class WaveTableLoader
    {
        // CSV 형식: enemyId,count,spawnInterval (첫 줄 헤더)
        public static List<WaveRow> Load(TextAsset csv)
        {
            var rows = new List<WaveRow>();
            if (csv == null) return rows;

            string[] lines = csv.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                string[] cols = line.Split(',');
                if (cols.Length < 3) continue;

                if (!int.TryParse(cols[1].Trim(), out int count)) continue;
                if (!float.TryParse(cols[2].Trim(), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out float interval)) continue;

                rows.Add(new WaveRow
                {
                    enemyId       = cols[0].Trim(),
                    count         = count,
                    spawnInterval = interval,
                });
            }
            return rows;
        }
    }
}
