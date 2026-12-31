using Unity.Cinemachine;
using UnityEngine;

// Rung camera khi nhan vat mat mau. Gan cung GameObject voi PlayerHealth / EnemyHealth.
[RequireComponent(typeof(CinemachineImpulseSource))]
public class CameraShakeOnHit : MonoBehaviour
{
    public float force = 0.2f; // do manh cua rung

    private CinemachineImpulseSource impulseSource;
    private IHealth health;

    private void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
        health = GetComponent<IHealth>();
    }

    private void OnEnable() { health.OnDamaged += Shake; }
    private void OnDisable() { health.OnDamaged -= Shake; }

    private void Shake()
    {
        impulseSource.GenerateImpulse(force);
    }
}
