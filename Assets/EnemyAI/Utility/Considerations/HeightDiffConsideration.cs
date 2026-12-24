using UnityEngine;

// Player cao hon enemy bao nhieu: 0 = ngang hoac thap hon, 1 = cao hon maxHeight.
[CreateAssetMenu(menuName = "AI/Utility/Considerations/HeightDiff", fileName = "C_HeightDiff")]
public class HeightDiffConsideration : Consideration
{
    [Tooltip("Chenh lech chieu cao (don vi world) tuong ung input = 1.")]
    public float maxHeight = 4f;

    public override float GetInput(AIContext ctx) => ctx.heightDiff / Mathf.Max(0.01f, maxHeight);
}
