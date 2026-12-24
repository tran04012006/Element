using UnityEngine;

// Khoang cach toi Player chia cho tam nhin cua sensor: 0 = sat ben, 1 = xa/khong thay.
[CreateAssetMenu(menuName = "AI/Utility/Considerations/DistanceToTarget", fileName = "C_DistanceToTarget")]
public class DistanceToTargetConsideration : Consideration
{
    public override float GetInput(AIContext ctx) => ctx.normalizedDistance;
}
