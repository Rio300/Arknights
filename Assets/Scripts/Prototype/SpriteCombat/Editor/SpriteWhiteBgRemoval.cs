using System.IO;
using UnityEditor;
using UnityEngine;

// Menu: BWN ▶ Prototype ▶ Remove White Bg
// Reads each sprite sheet from the source folder, replaces white/near-white pixels
// with transparency, and saves the result to a Transparent/ subfolder.
// Originals are never modified.
namespace Prototype.SpriteCombat.Editor
{
    public static class SpriteWhiteBgRemoval
    {
        static readonly string[] States = { "idle_4f", "walk_4f", "attack_4f", "hit_4f", "die_4f" };

        [MenuItem("BWN/Prototype/Remove White Bg - Seoha")]
        static void RemoveSeoha() =>
            Process("Assets/Art/Characters/Seoha/SpritePrototype", "seoha_",
                    "Assets/Art/Characters/Seoha/SpritePrototype/Transparent");

        [MenuItem("BWN/Prototype/Remove White Bg - Irin")]
        static void RemoveIrin() =>
            Process("Assets/Art/Characters/Irin", "Irin_",
                    "Assets/Art/Characters/Irin/Transparent");

        [MenuItem("BWN/Prototype/Remove White Bg - Soa")]
        static void RemoveSoa() =>
            Process("Assets/Art/Characters/Soa", "soa_",
                    "Assets/Art/Characters/Soa/Transparent");

        [MenuItem("BWN/Prototype/Remove White Bg - ChairFigure")]
        static void RemoveChairFigure() =>
            Process("Assets/Art/Enemies/ChairFigure/SpritePrototype", "chair-figure_",
                    "Assets/Art/Enemies/ChairFigure/SpritePrototype/Transparent");

        // ── Core ──────────────────────────────────────────────────────────────

        static void Process(string srcDir, string prefix, string outDir)
        {
            EnsureFolder(outDir);
            int done = 0;

            foreach (string state in States)
            {
                string srcPath = $"{srcDir}/{prefix}{state}.png";
                string dstPath = $"{outDir}/{prefix}{state}.png";

                if (!File.Exists(Path.GetFullPath(srcPath)))
                {
                    Debug.LogWarning($"[BWN] Not found: {srcPath}");
                    continue;
                }

                RemoveBg(srcPath, dstPath);
                done++;
            }

            AssetDatabase.Refresh();
            Debug.Log($"[BWN] White bg removed: {done} sheets → {outDir}");
        }

        static void RemoveBg(string srcAssetPath, string dstAssetPath)
        {
            // Pass 1 — make texture readable so we can access pixels.
            var importer = AssetImporter.GetAtPath(srcAssetPath) as TextureImporter;
            if (importer == null) { Debug.LogError($"[BWN] No importer: {srcAssetPath}"); return; }

            importer.textureType        = TextureImporterType.Default;
            importer.isReadable         = true;
            importer.mipmapEnabled      = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var src = AssetDatabase.LoadAssetAtPath<Texture2D>(srcAssetPath);
            var pix = src.GetPixels32();

            // White-threshold removal using min-channel heuristic.
            // min(R,G,B) is high only when all channels are bright (= white or near-white).
            // Dark character pixels have at least one low channel.
            const int HardWhite = 237; // 93% brightness → fully transparent
            const int SoftEdge  = 200; // 78% brightness → fade starts here

            for (int i = 0; i < pix.Length; i++)
            {
                int minCh = Mathf.Min(pix[i].r, Mathf.Min(pix[i].g, pix[i].b));

                if (minCh >= HardWhite)
                {
                    pix[i].a = 0;
                }
                else if (minCh >= SoftEdge)
                {
                    float t = (minCh - SoftEdge) / (float)(HardWhite - SoftEdge);
                    pix[i].a = (byte)Mathf.RoundToInt(255f * (1f - t));
                }
                // else: alpha stays at 255 (character pixel)
            }

            // Write transparent PNG next to the originals.
            var dst = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
            dst.SetPixels32(pix);

            string absPath = Path.GetFullPath(dstAssetPath);
            File.WriteAllBytes(absPath, dst.EncodeToPNG());
            Object.DestroyImmediate(dst);

            // Pass 2 — reset source texture to Sprite mode (undoes readable).
            importer.textureType = TextureImporterType.Sprite;
            importer.isReadable  = false;
            importer.SaveAndReimport();
        }

        static void EnsureFolder(string path)
        {
            string[] parts   = path.Split('/');
            string   current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
