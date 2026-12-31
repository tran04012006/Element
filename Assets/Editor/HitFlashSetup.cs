using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tao material SpriteFlash va gan no cho SpriteRenderer cua moi object co HitFlash (Water, Monk).
public static class HitFlashSetup
{
    private const string ShaderPath = "Assets/EnemyAI/SpriteFlash.shader";
    private const string MaterialPath = "Assets/EnemyAI/SpriteFlash.mat";

    [MenuItem("Tools/Setup Hit Flash")]
    public static void Setup()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("Hay thoat Play Mode truoc, neu khong scene se khong duoc luu");
            return;
        }

        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
        if (shader == null)
        {
            Debug.LogError($"Khong tim thay shader: {ShaderPath}");
            return;
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, MaterialPath);
            AssetDatabase.SaveAssets();
        }

        int count = 0;
        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (HitFlash flash in root.GetComponentsInChildren<HitFlash>(true))
            {
                if (!flash.TryGetComponent(out SpriteRenderer sprite)) continue;

                Undo.RecordObject(sprite, "Setup Hit Flash");
                sprite.sharedMaterial = material;
                PrefabUtility.RecordPrefabInstancePropertyModifications(sprite);
                EditorSceneManager.MarkSceneDirty(flash.gameObject.scene);
                count++;
            }
        }

        if (count == 0)
            Debug.LogWarning("Chua co object nao gan HitFlash trong scene. Them HitFlash vao nhan vat roi chay lai menu");
        else
            Debug.Log($"Da gan material SpriteFlash cho {count} object. Nho luu scene (Ctrl+S)");
    }
}
