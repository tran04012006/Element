using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Dung Cinemachine Camera + Impulse Listener, va gan CameraShakeOnHit cho Monk va Water.
// Chay lai nhieu lan duoc: chi them cai con thieu, khong ghi de gia tri da chinh.
public static class CameraShakeSetup
{
    private const float PlayerForce = 0.3f; // minh bi danh thi rung manh hon
    private const float EnemyForce = 0.15f;

    [MenuItem("Tools/Setup Camera Shake")]
    public static void Setup()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("Hay thoat Play Mode truoc, neu khong scene se khong duoc luu");
            return;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("Khong tim thay camera co tag MainCamera");
            return;
        }

        if (!mainCamera.TryGetComponent(out CinemachineBrain _))
            Undo.AddComponent<CinemachineBrain>(mainCamera.gameObject);

        CinemachineCamera cam = Object.FindAnyObjectByType<CinemachineCamera>();
        if (cam == null)
        {
            // giu nguyen vi tri va do zoom cua Main Camera, khong bam theo ai
            var go = new GameObject("Cinemachine Camera");
            Undo.RegisterCreatedObjectUndo(go, "Setup Camera Shake");
            go.transform.SetPositionAndRotation(mainCamera.transform.position, mainCamera.transform.rotation);
            cam = go.AddComponent<CinemachineCamera>();
            cam.Lens = LensSettings.FromCamera(mainCamera);
        }

        if (!cam.TryGetComponent(out CinemachineImpulseListener _))
            Undo.AddComponent<CinemachineImpulseListener>(cam.gameObject);

        int count = 0;
        foreach (PlayerHealth player in Object.FindObjectsByType<PlayerHealth>(FindObjectsInactive.Include))
            count += AddShake(player.gameObject, PlayerForce);
        foreach (EnemyHealth enemy in Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include))
            count += AddShake(enemy.gameObject, EnemyForce);

        EditorSceneManager.MarkSceneDirty(mainCamera.gameObject.scene);
        Debug.Log($"Da them CameraShakeOnHit cho {count} object. Nho luu scene (Ctrl+S)");
    }

    private static int AddShake(GameObject target, float force)
    {
        if (target.TryGetComponent(out CameraShakeOnHit _)) return 0;

        // RequireComponent tu them CinemachineImpulseSource
        CameraShakeOnHit shake = Undo.AddComponent<CameraShakeOnHit>(target);
        shake.force = force;

        CinemachineImpulseSource source = target.GetComponent<CinemachineImpulseSource>();
        source.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
        source.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
        source.ImpulseDefinition.ImpulseDuration = 0.15f;
        source.DefaultVelocity = Vector3.down;
        return 1;
    }
}
