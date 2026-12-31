using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tao GameObject HitFeedback chua HitFeedbackPlayer, HitStop va CinemachineImpulseSource (dung chung ca scene).
// Neu hai script dang gan tren nhan vat thi chuyen sang day.
// Chay lai nhieu lan duoc: chi them cai con thieu, khong ghi de gia tri da chinh.
public static class HitFeedbackSetup
{
    private const string ObjectName = "HitFeedback";

    [MenuItem("Tools/Setup Hit Feedback")]
    public static void Setup()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("Hay thoat Play Mode truoc, neu khong scene se khong duoc luu");
            return;
        }

        GameObject host = null;
        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == ObjectName)
                host = root;
        }
        if (host == null)
        {
            host = new GameObject(ObjectName);
            Undo.RegisterCreatedObjectUndo(host, "Setup Hit Feedback");
        }

        if (!host.TryGetComponent(out CinemachineImpulseSource _))
        {
            CinemachineImpulseSource source = Undo.AddComponent<CinemachineImpulseSource>(host);
            // giong CameraShakeSetup
            source.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            source.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            source.ImpulseDefinition.ImpulseDuration = 0.15f;
            source.DefaultVelocity = Vector3.down;
        }

        MoveToHost<HitStop>(host);
        MoveToHost<HitFeedbackPlayer>(host);

        Selection.activeGameObject = host;
        EditorSceneManager.MarkSceneDirty(host.scene);
        Debug.Log("Da setup HitFeedback. Nho luu scene (Ctrl+S)", host);
    }

    // Singleton: chi giu mot ban tren host, xoa cac ban o object khac.
    private static void MoveToHost<T>(GameObject host) where T : MonoBehaviour
    {
        bool hasComponent = host.TryGetComponent(out T target);
        if (!hasComponent)
            target = Undo.AddComponent<T>(host);

        foreach (T other in Object.FindObjectsByType<T>(FindObjectsInactive.Include))
        {
            if (other == target) continue;

            if (!hasComponent)
            {
                EditorUtility.CopySerialized(other, target); // giu gia tri da chinh trong Inspector
                hasComponent = true;
            }
            Debug.Log($"Chuyen {typeof(T).Name} tu {other.name} sang {host.name}");
            Undo.DestroyObjectImmediate(other);
        }
    }
}
