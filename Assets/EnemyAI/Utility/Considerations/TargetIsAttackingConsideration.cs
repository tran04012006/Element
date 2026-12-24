using UnityEngine;

// 1 khi Player dang ra don (currentAttackType != NoAttack).
[CreateAssetMenu(menuName = "AI/Utility/Considerations/TargetIsAttacking", fileName = "C_TargetIsAttacking")]
public class TargetIsAttackingConsideration : Consideration
{
    public override float GetInput(AIContext ctx) => ctx.targetIsAttacking ? 1f : 0f;
}
