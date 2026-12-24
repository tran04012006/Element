using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class SpriteSheetMerger
{
    [MenuItem("Assets/Gop thanh Sprite Sheet")]
    private static void Merge()
    {
        // NaturalCompare: frame 2 dung truoc frame 10
        string[] paths = Selection.GetFiltered<Texture2D>(SelectionMode.Assets)
            .Select(t => AssetDatabase.GetAssetPath(t)).ToArray();
        System.Array.Sort(paths, EditorUtility.NaturalCompare);
        if (paths.Length < 2) { Debug.LogWarning("Hay chon it nhat 2 anh."); return; }

        // Doc thang file PNG nen khong can bat Read/Write
        Texture2D[] frames = paths.Select(p =>
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(p));
            return t;
        }).ToArray();

        int w = frames[0].width, h = frames[0].height;
        if (frames.Any(f => f.width != w || f.height != h))
        {
            Debug.LogError("Cac anh phai cung kich thuoc.");
            return;
        }

        var sheet = new Texture2D(w * frames.Length, h, TextureFormat.RGBA32, false);
        for (int i = 0; i < frames.Length; i++)
            sheet.SetPixels32(i * w, 0, w, h, frames[i].GetPixels32());

        string output = AssetDatabase.GenerateUniqueAssetPath(
            Path.GetDirectoryName(paths[0]).Replace('\\', '/') + "/sheet.png");
        File.WriteAllBytes(output, sheet.EncodeToPNG());
        AssetDatabase.ImportAsset(output);

        // Cai dat cho pixel art: khong loc, khong nen, khong bi thu nho
        var importer = (TextureImporter)AssetImporter.GetAtPath(output);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.maxTextureSize = 8192;
        importer.SaveAndReimport();

        if (sheet.width > 8192)
            Debug.LogWarning("Sheet rong hon 8192px, Unity se thu nho anh. Nen chia thanh nhieu hang.");

        Debug.Log($"Da tao {output}: {frames.Length} cot, 1 hang");
    }
}