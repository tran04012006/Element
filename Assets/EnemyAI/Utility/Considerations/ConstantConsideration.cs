using UnityEngine;

// Gia tri co dinh, dung lam diem nen (vi du cho Idle).
[CreateAssetMenu(menuName = "AI/Utility/Considerations/Constant", fileName = "C_Constant")]
public class ConstantConsideration : Consideration
{
    //dùng cho idle. Như vậy idle luôn có điểm 0.2 nhân với weight của nó
    //nếu action nào trên 0.2 thì thắng idle, enemy làm theo hành động đó
    //nếu dưới 0.2, nghĩa là chúng ko cần làm gì, vậy chỉ cần idle là được
    [Range(0f, 1f)] public float value = 0.2f;

    public override float GetInput(AIContext ctx) => value;
}
