using System.Collections.Generic;
using UnityEngine;

//ScriptableObject, được dùng để chứa dữ liệu, hình ảnh
[CreateAssetMenu(menuName = "AI/Utility/Action", fileName = "A_NewAction")]
public class UtilityAction : ScriptableObject
{
    public EnemyActionType actionType;
    [Range(0f, 2f)] public float weight = 1f;
    [Tooltip("So giay truoc khi hanh dong nay duoc chon lai. 0 = khong co cooldown.")]
    public float cooldown = 0f;
    [Tooltip("Co duoc chon khi enemy dang o tren khong khong (vi du AirAttack).")]
    public bool usableInAir = false;
    //danh sách các consideration của mỗi action (điều kiện để bắt đầu)
    public List<Consideration> considerations = new List<Consideration>();
    //danh sách các consideration cho câu hỏi "khi nào cần tiếp tục"
    public List<Consideration> continueConsiderations = new List<Consideration>();
    /*
    **Surf: C_CanSee, C_Grounded, C_NotInRange
    */

    // Tich cac consideration, co compensation factor de hanh dong nhieu consideration khong bi thiet.
    public float Score(AIContext ctx, bool isRunning)
    {
        List<Consideration> list;
        if (isRunning == true && continueConsiderations.Count > 0)
            list = continueConsiderations;
        else
            list = considerations;

        float score = 1f;
        int count = 0;

        foreach (Consideration c in list)
        {
            if (c == null)
                continue;

            score *= c.Evaluate(ctx);
            count++;
            if (score <= 0f)
                return 0f;
        }

        if (count > 1)
        {
            float modFactor = 1f - 1f / count;
            float makeUp = (1f - score) * modFactor;
            score += makeUp * score;
        }

        return score * weight;
    }
}
