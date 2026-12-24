using UnityEngine;

// 1 khi enemy dang dung tren dat (tag isGround).
[CreateAssetMenu(menuName = "AI/Utility/Considerations/IsGrounded", fileName = "C_IsGrounded")]
public class IsGroundedConsideration : Consideration
{
    public override float GetInput(AIContext ctx) => ctx.isGrounded ? 1f : 0f;
}
