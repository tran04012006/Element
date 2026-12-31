using UnityEngine;

// Thong so cam giac va cham cua mot don danh. Moi loai don (nhe, nang) la mot asset rieng.
[CreateAssetMenu(fileName = "HitFeedbackProfile", menuName = "Combat/Hit Feedback Profile")]
public class HitFeedbackProfile : ScriptableObject
{
    [Header("Camera Shake")]
    public float impulseForce = 0.3f;

    [Header("Hit Stop")]
    public float hitStopDuration = 0.05f;
}
