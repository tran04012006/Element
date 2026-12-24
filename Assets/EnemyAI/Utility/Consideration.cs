using UnityEngine;

// Mot yeu to de cham diem hanh dong.
// GetInput tra ve gia tri tho da chuan hoa 0..1, responseCurve bien no thanh diem 0..1.
// Muon "dao nguoc" (vi du NOT InAttackRange) chi can ve curve di tu 1 xuong 0.
public abstract class Consideration : ScriptableObject
{
    [TextArea] public string note;
    public AnimationCurve responseCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    public abstract float GetInput(AIContext ctx);

    public float Evaluate(AIContext ctx)
    {
        float input = Mathf.Clamp01(GetInput(ctx));
        return Mathf.Clamp01(responseCurve.Evaluate(input));
    }
}
