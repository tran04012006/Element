using System;
using System.Collections.Generic;
using UnityEngine;

// Bo nao Utility AI: dinh ky cham diem moi UtilityAction va chon hanh dong diem cao nhat.
// Cac State chi thuc thi; viec chuyen state do Brain quyet dinh (tru TakeHit/Death va Recover).
[RequireComponent(typeof(EnemyController))]
public class UtilityBrain : MonoBehaviour
{
    [Serializable]
    public struct ScoreEntry
    {
        public string action;
        public float score;
        public bool onCooldown;
    }

    public List<UtilityAction> actions = new List<UtilityAction>();

    // khoảng tgian giữa 2 lần suy nghĩ
    public float decisionInterval = 0.15f; 
    
    [Tooltip("Diem cong them cho hanh dong dang chay, tranh nhay qua lai giua 2 hanh dong diem gan nhau.")]
    [Range(0f, 0.5f)] public float momentumBonus = 0.1f;

    [Header("Debug (chi doc)")]
    [SerializeField] private UtilityAction currentAction;
    [SerializeField] private List<ScoreEntry> lastScores = new List<ScoreEntry>();

    private EnemyController controller;
    //readonly: chỉ được tham chiếu một lần, sau đó
    //ko tham chiếu lại được nữa, nhưng vẫn có thể
    //thay đổi giá trị của nó
    private readonly AIContext ctx = new AIContext();
    private readonly Dictionary<UtilityAction, float> readyAt = new Dictionary<UtilityAction, float>();
    private float timer;

    private void Awake()
    {
        controller = GetComponent<EnemyController>();
    }

    private void Update()
    {
        if (controller.IsDead)
        {
            enabled = false;
            return;
        }

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;
        timer = decisionInterval;

        if (controller.IsBusy)
            return;

        DecideBestAction();
    }

    private void DecideBestAction()
    {
        ctx.Refresh(controller);
        lastScores.Clear();

        UtilityAction best = null;
        float bestScore = 0f;

        foreach (UtilityAction action in actions)
        {
            if (action == null)
                continue;

            bool isRunning = IsRunning(action);
            bool onCooldown = false;

            if (!isRunning)                                
            {
                //kiểm tra hành động có đang coolDown ko
                float t;
                bool found = readyAt.TryGetValue(action, out t);
                //found == false: action chưa bao giờ được dùng
                // found == true: đã được dùng
                if (found)                                
                {
                    if (Time.time < t)                     
                    {
                        onCooldown = true;
                    }
                }
            }
            bool blockedInAir = !ctx.isGrounded && !action.usableInAir;

            float score = (onCooldown || blockedInAir) ? 0f : 
            action.Score(ctx, isRunning);
            if (isRunning && score > 0f)
                //ngăn ko cho 2 hành động đổi qua lại liên tục,
                //trong trường hợp 2 hành động cứ liên tục chênh nhau 
                //một khoảng rất nhỏ
                score += momentumBonus;

            lastScores.Add(new ScoreEntry { action = action.name, 
            score = score, onCooldown = onCooldown });

            if (score > bestScore)
            {
                bestScore = score;
                best = action;
            }
        }

        // Khong co hanh dong nao hop le (vi du dang nhay): giu nguyen state hien tai.
        if (best == null || IsRunning(best))
            return;

        currentAction = best;
        if (best.cooldown > 0f)
            readyAt[best] = Time.time + best.cooldown;
        controller.ChangeState(controller.GetState(best.actionType));
    }

    //kiểm tra xem action đã được Brain chọn và enemy vẫn đang làm nó hay ko
    private bool IsRunning(UtilityAction action)
    {
        return action == currentAction && controller.CurrentState == controller.GetState(action.actionType);
    }
}
