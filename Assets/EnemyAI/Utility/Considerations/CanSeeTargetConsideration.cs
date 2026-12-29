using UnityEngine;

// 1 khi sensor thay (hoac vua moi thay) Player.
[CreateAssetMenu(menuName = "AI/Utility/Considerations/CanSeeTarget", fileName = "C_CanSeeTarget")]
public class CanSeeTargetConsideration : Consideration
{
    public override float GetInput(AIContext ctx) => 
    ctx.canSeeTarget ? 1f : 0f;
}
