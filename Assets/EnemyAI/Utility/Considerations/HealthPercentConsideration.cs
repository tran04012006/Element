using UnityEngine;

// Phan tram mau con lai cua enemy (0..1).
[CreateAssetMenu(menuName = "AI/Utility/Considerations/HealthPercent", fileName = "C_HealthPercent")]
public class HealthPercentConsideration : Consideration
{
    public override float GetInput(AIContext ctx) => ctx.healthPercent;
}
