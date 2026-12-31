using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Tao prefab HitSparks (tia lua bung ra khi don danh trung) va gan HitSparkPool vao object HitFeedback trong scene.
// Prefab da co Burst thi giu nguyen thong so hat, chi dam bao phan pooling (HitSpark, Callback, tat Loop).
// Chay lai nhieu lan duoc. Muon tao lai tu dau thi xoa prefab roi chay menu.
public static class HitSparksSetup
{
    private const string Folder = "Assets/Effects";
    private const string PrefabPath = Folder + "/HitSparks.prefab";
    private const string HostName = "HitFeedback";

    [MenuItem("Tools/Setup Hit Sparks")]
    public static void Setup()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("Hay thoat Play Mode truoc, neu khong scene se khong duoc luu");
            return;
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab != null && !prefab.TryGetComponent(out ParticleSystem _))
        {
            Debug.LogError("HitSparks khong co ParticleSystem. Xoa prefab roi chay lai menu", prefab);
            return;
        }

        prefab = prefab == null ? CreatePrefab() : UpdatePrefab();
        SetupPool(prefab.GetComponent<HitSpark>());
    }

    private static void SetupPool(HitSpark prefab)
    {
        GameObject host = null;
        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == HostName)
                host = root;
        }
        if (host == null)
        {
            Debug.LogError($"Khong tim thay object {HostName} trong scene. Chay Tools/Setup Hit Feedback truoc");
            return;
        }

        if (!host.TryGetComponent(out HitSparkPool pool))
            pool = Undo.AddComponent<HitSparkPool>(host);

        var serialized = new SerializedObject(pool);
        SerializedProperty prefabField = serialized.FindProperty("prefab");
        if (prefabField.objectReferenceValue == null)
        {
            prefabField.objectReferenceValue = prefab;
            serialized.ApplyModifiedProperties();
        }

        Selection.activeGameObject = host;
        EditorSceneManager.MarkSceneDirty(host.scene);
        Debug.Log("Da setup HitSparks va HitSparkPool. Nho luu scene (Ctrl+S)", host);
    }

    private static GameObject CreatePrefab()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "Effects");

        var temp = new GameObject("HitSparks");
        try
        {
            ParticleSystem particles = temp.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // duration chi doi duoc khi da dung
            SetupMain(particles.main);
            SetupBurst(particles);
            SetupPooling(temp);

            // AddComponent khong gan san material, thieu thi hat bi mau hong
            if (GraphicsSettings.currentRenderPipeline != null)
                temp.GetComponent<ParticleSystemRenderer>().sharedMaterial =
                    GraphicsSettings.currentRenderPipeline.defaultParticleMaterial;

            return PrefabUtility.SaveAsPrefabAsset(temp, PrefabPath);
        }
        finally
        {
            Object.DestroyImmediate(temp);
        }
    }

    private static GameObject UpdatePrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            ParticleSystem particles = root.GetComponent<ParticleSystem>();
            if (particles.emission.burstCount == 0)
                SetupBurst(particles);
            SetupPooling(root);
            return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // OnParticleSystemStopped chi duoc goi khi Stop Action la Callback va khong Loop
    private static void SetupPooling(GameObject root)
    {
        if (!root.TryGetComponent(out HitSpark _))
            root.AddComponent<HitSpark>();

        ParticleSystem.MainModule main = root.GetComponent<ParticleSystem>().main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    private static void SetupMain(ParticleSystem.MainModule main)
    {
        main.loop = false;
        main.duration = 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
        main.gravityModifier = 0.5f;
    }

    private static void SetupBurst(ParticleSystem particles)
    {
        // 15 hat bung ra cung luc, khong phat lien tuc
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 15) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.1f;

        // trang -> vang, sang ro nua dau roi mo dan
        var gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(new Color32(255, 214, 51, 255), 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            });
        ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
        color.enabled = true;
        color.color = gradient;

        var particleRenderer = particles.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Stretch;
        particleRenderer.velocityScale = 0.03f; // Speed Scale trong Inspector
        particleRenderer.lengthScale = 2f;
        particleRenderer.sortingOrder = 20; // ve truoc nhan vat
    }
}
