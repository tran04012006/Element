using UnityEngine;

// 1 khi Player dang o trong trigger Attack cua enemy.
[CreateAssetMenu(menuName = "AI/Utility/Considerations/InAttackRange", fileName = "C_InAttackRange")]
public class InAttackRangeConsideration : Consideration
{
    public override float GetInput(AIContext ctx) => ctx.inAttackRange ? 1f : 0f;
}
