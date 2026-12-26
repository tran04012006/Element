using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Cong cu dung Animator cho Ground Monk (player).
// - Clip rong (chua co frame) se duoc dien sprite tu thu muc png tuong ung.
// - Moi gia tri Status co mot Any State transition, xoa het transition cu giua cac state.
// - Them event Recover / DealDamage neu clip chua co, xoa event EnableHitBox / DisableHitBox cu.
// Chay lai nhieu lan duoc: clip da co frame va event da chinh tay se duoc giu nguyen.
public static class MonkAnimatorSetup
{
    private const string Root = "Assets/Monk/Elementals_ground_monk_FREE_v1.3/png/";
    private const string ControllerPath = Root + "idle/idle_1_0.controller";
    private const string StatusParam = "Status";
    private const float FramesPerSecond = 12f; // giong cac clip Monk co san (moi frame ~0.083s)

    private struct ClipEntry
    {
        public string path;
        public int status;
        public bool loop;
        public bool recover;       // them event Recover o cuoi clip
        public float dealDamageTime; // giay, them event DealDamage neu clip chua co; am = khong gay sat thuong
        public string spriteFolder; // dung de dien frame khi clip rong

        public ClipEntry(string path, int status, bool loop, bool recover, float dealDamageTime = -1f, string spriteFolder = null)
        {
            this.path = Root + path;
            this.status = status;
            this.loop = loop;
            this.recover = recover;
            this.dealDamageTime = dealDamageTime;
            this.spriteFolder = spriteFolder != null ? Root + spriteFolder : null;
        }
    }

    // Phai khop voi cac gia tri Status trong Assets/PlayerStatePattern/*.cs
    private static readonly ClipEntry[] Clips =
    {
        new ClipEntry("idle/Monk_Idle.anim",           0,  loop: true,  recover: false),
        new ClipEntry("run/Monk_Run.anim",             1,  loop: true,  recover: false),
        new ClipEntry("j_up/Monk_Jump.anim",           2,  loop: false, recover: false),
        new ClipEntry("meditate/Monk_atk1.anim",       3,  loop: false, recover: true, dealDamageTime: 0.3333f),
        new ClipEntry("2_atk/Monk_atk2.anim",          4,  loop: false, recover: true, dealDamageTime: 0.4667f),
        new ClipEntry("2_atk/Monk_atk3.anim",          5,  loop: false, recover: true, dealDamageTime: 0.3f), // truoc event Recover o 0.53s
        new ClipEntry("air_atk/Monk_AirAttack.anim",   6,  loop: false, recover: true, dealDamageTime: 0.3667f),
        new ClipEntry("defend/Monk_TakeHit.anim",      7,  loop: false, recover: true),
        new ClipEntry("j_down/Monk_down.anim",         8,  loop: true,  recover: false),
        new ClipEntry("Monk_Roll.anim",                9,  loop: false, recover: true,  spriteFolder: "roll"),
        new ClipEntry("Monk_Spattack.anim",            10, loop: false, recover: true,  dealDamageTime: 1.2833f, spriteFolder: "sp_atk"),
        new ClipEntry("defend/Monk_Defend.anim",       11, loop: true,  recover: false),
        new ClipEntry("meditate/Monk_Meditate.anim",   12, loop: true,  recover: false, spriteFolder: "meditate"),
        new ClipEntry("MonkDeath.anim",                13, loop: false, recover: false, spriteFolder: "death"),
        new ClipEntry("Monk_TakeHitRecover.anim",      14, loop: false, recover: true),
    };

    [MenuItem("Tools/Monk/Setup Animator")]
    public static void SetupAnimator()
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogError($"Khong tim thay Animator Controller: {ControllerPath}");
            return;
        }

        Undo.RegisterCompleteObjectUndo(controller, "Setup Monk Animator");

        if (controller.parameters.All(p => p.name != StatusParam))
            controller.AddParameter(StatusParam, AnimatorControllerParameterType.Int);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        var stateByEntry = new Dictionary<int, AnimatorState>();
        AnimatorState idleState = null;

        foreach (ClipEntry entry in Clips)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(entry.path);
            if (clip == null)
            {
                Debug.LogWarning($"Bo qua: khong tim thay clip {entry.path}");
                continue;
            }

            FillEmptyClip(clip, entry);
            ConfigureClip(clip, entry);

            AnimatorState state = FindOrCreateState(sm, clip);
            state.name = $"{clip.name} ({entry.status})";
            stateByEntry[entry.status] = state;
            if (entry.status == 0)
                idleState = state;
        }

        var managedStates = new HashSet<AnimatorState>(stateByEntry.Values);

        // Xoa transition cu giua cac state, chi giu Any State -> state theo Status.
        foreach (AnimatorState state in managedStates)
        {
            foreach (AnimatorStateTransition t in state.transitions.ToArray())
                state.RemoveTransition(t);
        }

        foreach (AnimatorStateTransition t in sm.anyStateTransitions.ToArray())
        {
            if (t.destinationState != null && managedStates.Contains(t.destinationState))
                sm.RemoveAnyStateTransition(t);
        }

        foreach (KeyValuePair<int, AnimatorState> pair in stateByEntry.OrderBy(p => p.Key))
        {
            AnimatorStateTransition t = sm.AddAnyStateTransition(pair.Value);
            t.hasExitTime = false;
            t.hasFixedDuration = true;
            t.duration = 0f;
            t.canTransitionToSelf = false;
            t.AddCondition(AnimatorConditionMode.Equals, pair.Key, StatusParam);
        }

        if (idleState != null)
            sm.defaultState = idleState;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log($"Monk Animator: da cau hinh {managedStates.Count} state voi Any State transition theo '{StatusParam}'.");
    }

    // Clip chua co sprite curve -> dien tat ca sprite trong thu muc, sap xep theo so o cuoi ten file.
    private static void FillEmptyClip(AnimationClip clip, ClipEntry entry)
    {
        if (entry.spriteFolder == null)
            return;
        if (AnimationUtility.GetObjectReferenceCurveBindings(clip).Length > 0)
            return; // da co frame, giu nguyen

        List<Sprite> sprites = AssetDatabase.FindAssets("t:Texture2D", new[] { entry.spriteFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .OrderBy(FrameNumber)
            .SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>().OrderBy(s => s.name))
            .ToList();

        if (sprites.Count == 0)
        {
            Debug.LogWarning($"Khong co sprite trong {entry.spriteFolder} de dien vao {clip.name}");
            return;
        }

        float frameTime = 1f / FramesPerSecond;
        var keys = new ObjectReferenceKeyframe[sprites.Count + 1];
        for (int i = 0; i < sprites.Count; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i * frameTime, value = sprites[i] };
        // key cuoi lap lai frame cuoi de frame do co du thoi gian hien thi
        keys[sprites.Count] = new ObjectReferenceKeyframe { time = sprites.Count * frameTime, value = sprites[sprites.Count - 1] };

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        Debug.Log($"Da dien {sprites.Count} frame vao {clip.name} tu {entry.spriteFolder}");
    }

    private static int FrameNumber(string path)
    {
        Match m = Regex.Match(System.IO.Path.GetFileNameWithoutExtension(path), @"(\d+)$");
        return m.Success ? int.Parse(m.Groups[1].Value) : int.MaxValue;
    }

    private static void ConfigureClip(AnimationClip clip, ClipEntry entry)
    {
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = entry.loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        List<AnimationEvent> events = AnimationUtility.GetAnimationEvents(clip).ToList();
        float halfFrame = clip.frameRate > 0f ? 0.5f / clip.frameRate : 0.01f;
        float endTime = Mathf.Max(0f, clip.length - halfFrame);

        // Chi them khi chua co, de khong ghi de thoi diem da chinh tay trong Animation window.
        if (entry.recover && events.All(e => e.functionName != "Recover"))
            events.Add(new AnimationEvent { functionName = "Recover", time = endTime });

        // Event cua co che HitBox cu, PlayerController khong con cac ham nay.
        events.RemoveAll(e => e.functionName == "EnableHitBox" || e.functionName == "DisableHitBox");

        if (entry.dealDamageTime >= 0f && events.All(e => e.functionName != "DealDamage"))
            events.Add(new AnimationEvent { functionName = "DealDamage", time = Mathf.Min(entry.dealDamageTime, endTime) });

        AnimationUtility.SetAnimationEvents(clip, events.OrderBy(e => e.time).ToArray());
        EditorUtility.SetDirty(clip);
    }

    private static AnimatorState FindOrCreateState(AnimatorStateMachine sm, AnimationClip clip)
    {
        AnimatorState state = sm.states.Select(s => s.state).FirstOrDefault(s => s.motion == clip);
        if (state != null)
            return state;

        state = sm.AddState(clip.name);
        state.motion = clip;
        return state;
    }
}
