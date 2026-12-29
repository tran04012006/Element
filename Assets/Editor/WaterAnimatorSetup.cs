using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Cong cu dung Animator va du lieu Utility AI  
// cho Water Priestess.
// Ca hai menu deu chay lai duoc nhieu lan: 
// phan da co se duoc giu nguyen hoac cap nhat, 
// khong bi nhan doi.
public static class WaterAnimatorSetup
{
    private const string Root = "Assets/Water/Elementals_water_priestess_FREE_v1.1/png/";
    private const string ControllerPath = Root + "01_idle/Water.controller";
    private const string StatusParam = "Status";

    private const string DataFolder = "Assets/EnemyAI/Utility/Data";

    private struct ClipEntry
    {
        public string path;
        public int status;
        public bool loop;
        public bool recover;   // them event Recover o cuoi clip
        public bool applyHeal; // them event ApplyHeal o giua clip
        // Thoi diem trung don theo ti le do dai clip (0.5 = giua clip). -1 = khong gay sat thuong.
        public float dealDamageAt;

        public ClipEntry(string path, int status, bool loop, bool recover, bool applyHeal = false, float dealDamageAt = -1f)
        {
            this.path = Root + path;
            this.status = status;
            this.loop = loop;
            this.recover = recover;
            this.applyHeal = applyHeal;
            this.dealDamageAt = dealDamageAt;
        }
    }

    // Phai khop voi cac gia tri Status trong Assets/EnemyStatePattern/*.cs
    private static readonly ClipEntry[] Clips =
    {
        new ClipEntry("01_idle/Water_Idle.anim",          0,  loop: true,  recover: false),
        new ClipEntry("01_idle/Water_atk1.anim",          1,  loop: false, recover: true, dealDamageAt: 0.5f),
        new ClipEntry("13_take_hit/Water_takeHit.anim",   2,  loop: false, recover: true),
        new ClipEntry("02_walk/Water_Walk.anim",          3,  loop: true,  recover: false),
        new ClipEntry("02_walk/Water_surf.anim",          4,  loop: true,  recover: false),
        new ClipEntry("02_walk/Water_atk2.anim",          5,  loop: false, recover: true, dealDamageAt: 0.5f),
        new ClipEntry("02_walk/Water_atk3.anim",          6,  loop: false, recover: true, dealDamageAt: 0.6f),
        new ClipEntry("02_walk/Water_SuperAttack.anim",   7,  loop: false, recover: true, dealDamageAt: 0.6f),
        new ClipEntry("02_walk/AirAttack.anim",           8,  loop: false, recover: true, dealDamageAt: 0.5f),
        new ClipEntry("02_walk/Water_JumpUp.anim",        9,  loop: false, recover: false),
        new ClipEntry("02_walk/Water_JumpDown.anim",      10, loop: false, recover: false),
        new ClipEntry("02_walk/Water_Tumble.anim",        11, loop: false, recover: true),
        new ClipEntry("02_walk/Water_Depend.anim",        12, loop: true,  recover: false),
        new ClipEntry("02_walk/Water_Heal.anim",          13, loop: false, recover: true, applyHeal: true),
        new ClipEntry("02_walk/Water_Death.anim",         14, loop: false, recover: false),
        new ClipEntry("15_takehit_recover/Water_Takehit_Recover.anim", 15, loop: false, recover: true),
    };

    [MenuItem("Tools/Water/Setup Animator")]
    public static void SetupAnimator()
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogError($"Khong tim thay Animator Controller: {ControllerPath}");
            return;
        }

        Undo.RegisterCompleteObjectUndo(controller, "Setup Water Animator");

        if (controller.parameters.All(p => p.name != StatusParam))
            controller.AddParameter(StatusParam, AnimatorControllerParameterType.Int);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        var managedStates = new HashSet<AnimatorState>();
        AnimatorState idleState = null;

        foreach (ClipEntry entry in Clips)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(entry.path);
            if (clip == null)
            {
                Debug.LogWarning($"Bo qua: khong tim thay clip {entry.path}");
                continue;
            }

            ConfigureClip(clip, entry);

            AnimatorState state = FindOrCreateState(sm, clip, entry.status);
            managedStates.Add(state);
            if (entry.status == 0)
                idleState = state;
        }

        // Xoa transition cu giua cac state (Idle <-> atk1 <-> takeHit) de chi con Any State -> state.
        foreach (AnimatorState state in managedStates)
        {
            foreach (AnimatorStateTransition t in state.transitions.ToArray())
                state.RemoveTransition(t);
        }

        // Xoa Any State transition cu toi cac state nay, roi tao lai.
        foreach (AnimatorStateTransition t in sm.anyStateTransitions.ToArray())
        {
            if (t.destinationState != null && managedStates.Contains(t.destinationState))
                sm.RemoveAnyStateTransition(t);
        }

        foreach (ClipEntry entry in Clips)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(entry.path);
            AnimatorState state = clip != null ? FindState(sm, clip) : null;
            if (state == null)
                continue;

            AnimatorStateTransition t = sm.AddAnyStateTransition(state);
            t.hasExitTime = false;
            t.hasFixedDuration = true;
            t.duration = 0f;
            t.canTransitionToSelf = false;
            t.AddCondition(AnimatorConditionMode.Equals, entry.status, StatusParam);
        }

        if (idleState != null)
            sm.defaultState = idleState;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log($"Water Animator: da cau hinh {managedStates.Count} state voi Any State transition theo '{StatusParam}'.");
    }

    private static void ConfigureClip(AnimationClip clip, ClipEntry entry)
    {
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = entry.loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        List<AnimationEvent> events = AnimationUtility.GetAnimationEvents(clip)
            .Where(e => e.functionName != "Recover" && e.functionName != "ApplyHeal")
            .ToList();

        if (entry.recover)
        {
            // dat som nua frame de chac chan event duoc goi truoc khi clip dung
            float halfFrame = clip.frameRate > 0f ? 0.5f / clip.frameRate : 0.01f;
            events.Add(new AnimationEvent { functionName = "Recover", time = Mathf.Max(0f, clip.length - halfFrame) });
        }

        if (entry.applyHeal)
            events.Add(new AnimationEvent { functionName = "ApplyHeal", time = clip.length * 0.5f });

        // Chi them khi clip chua co DealDamage, de giu vi tri da keo tay trong Animation window.
        if (entry.dealDamageAt >= 0f && events.All(e => e.functionName != "DealDamage"))
            events.Add(new AnimationEvent { functionName = "DealDamage", time = clip.length * entry.dealDamageAt });

        AnimationUtility.SetAnimationEvents(clip, events.OrderBy(e => e.time).ToArray());
        EditorUtility.SetDirty(clip);
    }

    private static AnimatorState FindState(AnimatorStateMachine sm, AnimationClip clip)
    {
        return sm.states.Select(s => s.state).FirstOrDefault(s => s.motion == clip);
    }

    private static AnimatorState FindOrCreateState(AnimatorStateMachine sm, AnimationClip clip, int status)
    {
        AnimatorState state = FindState(sm, clip);
        if (state != null)
            return state;

        state = sm.AddState($"{clip.name} ({status})");
        state.motion = clip;
        return state;
    }

    // ---------------------------------------------------------------------------------------------

    [MenuItem("Tools/Water/Create Default Utility Assets")]
    public static void CreateDefaultUtilityAssets()
    {
        if (!AssetDatabase.IsValidFolder(DataFolder))
            AssetDatabase.CreateFolder("Assets/EnemyAI/Utility", "Data");

        AnimationCurve Linear() => AnimationCurve.Linear(0f, 0f, 1f, 1f);
        AnimationCurve Inverse() => AnimationCurve.Linear(0f, 1f, 1f, 0f);

        // --- Considerations ---
        var idleBase = GetOrCreateConsideration<ConstantConsideration>("C_IdleBase", c => { c.value = 0.2f; c.responseCurve = Linear(); });
        var canSee = GetOrCreateConsideration<CanSeeTargetConsideration>("C_CanSee", c => c.responseCurve = Linear());
        var cannotSee = GetOrCreateConsideration<CanSeeTargetConsideration>("C_CannotSee", c => c.responseCurve = Inverse());
        var inRange = GetOrCreateConsideration<InAttackRangeConsideration>("C_InRange", c => c.responseCurve = Linear());
        var notInRange = GetOrCreateConsideration<InAttackRangeConsideration>("C_NotInRange", c => c.responseCurve = Inverse());
        var grounded = GetOrCreateConsideration<IsGroundedConsideration>("C_Grounded", c => c.responseCurve = Linear());
        var airborne = GetOrCreateConsideration<IsGroundedConsideration>("C_Airborne", c => c.responseCurve = Inverse());
        var targetAttacking = GetOrCreateConsideration<TargetIsAttackingConsideration>("C_TargetAttacking", c => c.responseCurve = Linear());
        var distanceFar = GetOrCreateConsideration<DistanceToTargetConsideration>("C_DistanceFar",
            c => c.responseCurve = AnimationCurve.EaseInOut(0.5f, 0f, 1f, 1f));   // 0 khi gan hon 50% tam nhin
        var distanceNear = GetOrCreateConsideration<DistanceToTargetConsideration>("C_DistanceNear",
            c => c.responseCurve = AnimationCurve.EaseInOut(0f, 1f, 0.35f, 0f));  // 0 khi xa hon 35% tam nhin
        var distanceForHeal = GetOrCreateConsideration<DistanceToTargetConsideration>("C_DistanceSafeToHeal",
            c => c.responseCurve = AnimationCurve.Linear(0.4f, 0f, 1f, 1f));
        var healthLow = GetOrCreateConsideration<HealthPercentConsideration>("C_HealthLow",
            c => c.responseCurve = AnimationCurve.EaseInOut(0f, 1f, 0.5f, 0f));   // 0 khi con tren 50% mau
        var healthLowBoost = GetOrCreateConsideration<HealthPercentConsideration>("C_HealthLowBoost",
            c => c.responseCurve = AnimationCurve.Linear(0f, 1f, 1f, 0.4f));      // khong bao gio = 0
        var targetAbove = GetOrCreateConsideration<HeightDiffConsideration>("C_TargetAbove",
            c => { c.maxHeight = 4f; c.responseCurve = AnimationCurve.EaseInOut(0.3f, 0f, 1f, 1f); });

        // --- Actions ---
        var actions = new List<UtilityAction>
        {
            GetOrCreateAction("A_Idle",        EnemyActionType.Idle,        1.0f,  0f,  false, idleBase),
            GetOrCreateAction("A_Patrol",      EnemyActionType.Patrol,      0.3f,  0f,  false, cannotSee, grounded),
            GetOrCreateAction("A_Chase",       EnemyActionType.Chase,       0.6f,  0f,  false, canSee, notInRange, grounded),
            GetOrCreateAction("A_Surf",        EnemyActionType.Surf,        0.8f,  3f,  false, canSee, distanceFar, notInRange, grounded),
            GetOrCreateAction("A_Attack1",     EnemyActionType.Attack1,     0.9f,  0.8f, false, inRange, grounded),
            GetOrCreateAction("A_Attack2",     EnemyActionType.Attack2,     0.85f, 1.2f, false, inRange, grounded),
            GetOrCreateAction("A_Attack3",     EnemyActionType.Attack3,     0.8f,  2f,  false, inRange, grounded),
            GetOrCreateAction("A_SuperAttack", EnemyActionType.SuperAttack, 1.0f,  8f,  false, inRange, grounded, healthLowBoost),
            GetOrCreateAction("A_Jump",        EnemyActionType.Jump,        0.9f,  2f,  false, canSee, targetAbove, grounded),
            GetOrCreateAction("A_AirAttack",   EnemyActionType.AirAttack,   1.0f,  1.5f, true, airborne, distanceNear),
            GetOrCreateAction("A_Tumble",      EnemyActionType.Tumble,      0.95f, 4f,  false, targetAttacking, distanceNear, grounded),
            GetOrCreateAction("A_Defend",      EnemyActionType.Defend,      0.9f,  2f,  false, targetAttacking, inRange, grounded),
            GetOrCreateAction("A_Heal",        EnemyActionType.Heal,        1.0f,  10f, false, healthLow, distanceForHeal, grounded),
        };

        AssetDatabase.SaveAssets();

        // Gan vao UtilityBrain cua object dang chon (neu co).
        GameObject selected = Selection.activeGameObject;
        UtilityBrain brain = selected != null ? selected.GetComponent<UtilityBrain>() : null;
        if (brain != null)
        {
            Undo.RecordObject(brain, "Assign Utility Actions");
            brain.actions = actions;
            EditorUtility.SetDirty(brain);
            Debug.Log($"Da gan {actions.Count} action vao UtilityBrain cua '{selected.name}'.");
        }

        Debug.Log($"Utility AI: da tao/cap nhat asset trong {DataFolder}. " +
                  "Chon GameObject Water (co UtilityBrain) roi chay lai menu nay de tu gan danh sach action.");
    }

    // Asset da ton tai thi giu nguyen (khong ghi de curve ban da chinh).
    private static T GetOrCreateConsideration<T>(string name, System.Action<T> init) where T : Consideration
    {
        string path = $"{DataFolder}/Considerations/{name}.asset";
        if (!AssetDatabase.IsValidFolder($"{DataFolder}/Considerations"))
            AssetDatabase.CreateFolder(DataFolder, "Considerations");

        T existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null)
            return existing;

        T asset = ScriptableObject.CreateInstance<T>();
        init(asset);
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static UtilityAction GetOrCreateAction(string name, EnemyActionType type, float weight, float cooldown,
        bool usableInAir, params Consideration[] considerations)
    {
        string path = $"{DataFolder}/{name}.asset";
        UtilityAction existing = AssetDatabase.LoadAssetAtPath<UtilityAction>(path);
        if (existing != null)
            return existing;

        UtilityAction action = ScriptableObject.CreateInstance<UtilityAction>();
        action.actionType = type;
        action.weight = weight;
        action.cooldown = cooldown;
        action.usableInAir = usableInAir;
        action.considerations = considerations.ToList();
        AssetDatabase.CreateAsset(action, path);
        return action;
    }
}
