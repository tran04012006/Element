using UnityEngine;
using UnityEngine.Rendering.Universal;
using Unity.Cinemachine;

public class HitFeedbackPlayer : MonoBehaviour
{
    public static HitFeedbackPlayer Instance { get; private set; }
    private CinemachineImpulseSource impulseSource;

    [Header("Effect toggles (for comparison)")]
    [SerializeField] private bool useShake = true;
    [SerializeField] private bool useHitStop = true;
    private void Awake()
    {
        Instance = this;
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Play(HitFeedbackProfile profile, Vector3 hitPoint)
    {
        if (useShake) impulseSource.GenerateImpulse(profile.impulseForce);
        if (useHitStop) HitStop.Instance.Play(profile.hitStopDuration);
    }

}
