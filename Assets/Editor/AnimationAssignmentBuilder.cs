using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MonoPath.Editor
{
    public static class AnimationAssignmentBuilder
    {
        private const string AnimFolder = "Assets/Animations";
        private const string ScenePath = "Assets/Scenes/AnimationAssignment.unity";

        [MenuItem("MonoPath/Build Animation Assignment Scene")]
        public static void BuildAssignmentScene()
        {
            if (!AssetDatabase.IsValidFolder(AnimFolder))
                AssetDatabase.CreateFolder("Assets", "Animations");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = 4.8f;
                cam.transform.position = new Vector3(0f, 0f, -10f);
                cam.backgroundColor = new Color(0.08f, 0.10f, 0.14f, 1f);
            }

            BuildTask1Character();
            BuildTask2Object();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[AnimationAssignmentBuilder] Built Assets/Scenes/AnimationAssignment.unity");
        }

        private static void BuildTask1Character()
        {
            var root = new GameObject("Task1_Character");
            root.transform.position = new Vector3(-3.5f, 0f, 0f);
            var animator = root.AddComponent<Animator>();

            var body = new GameObject("Body");
            body.transform.SetParent(root.transform, false);

            CreatePart(body.transform, "Torso", Vector2.zero, new Vector2(0.45f, 0.65f), new Color(0.22f, 0.55f, 0.85f, 1f), ProceduralSprites.Square, 2);
            CreatePart(body.transform, "Head", new Vector2(0f, 0.58f), new Vector2(0.42f, 0.42f), new Color(0.95f, 0.82f, 0.70f, 1f), ProceduralSprites.Circle, 3);
            CreatePart(body.transform, "ArmL", new Vector2(-0.34f, 0.08f), new Vector2(0.14f, 0.48f), new Color(0.18f, 0.42f, 0.70f, 1f), ProceduralSprites.Square, 1);
            CreatePart(body.transform, "ArmR", new Vector2(0.34f, 0.08f), new Vector2(0.14f, 0.48f), new Color(0.18f, 0.42f, 0.70f, 1f), ProceduralSprites.Square, 3);
            CreatePart(body.transform, "LegL", new Vector2(-0.13f, -0.56f), new Vector2(0.16f, 0.50f), new Color(0.12f, 0.18f, 0.28f, 1f), ProceduralSprites.Square, 1);
            CreatePart(body.transform, "LegR", new Vector2(0.13f, -0.56f), new Vector2(0.16f, 0.50f), new Color(0.12f, 0.18f, 0.28f, 1f), ProceduralSprites.Square, 3);

            var idleClip = CreateClip($"{AnimFolder}/Task1_Idle.anim", true, clip =>
            {
                SetCurve(clip, "Body", typeof(Transform), "m_LocalPosition.y", (0f, 0f), (0.6f, 0.06f), (1.2f, 0f));
                SetCurve(clip, "Body/ArmL", typeof(Transform), "localEulerAnglesRaw.z", (0f, -4f), (0.6f, 4f), (1.2f, -4f));
                SetCurve(clip, "Body/ArmR", typeof(Transform), "localEulerAnglesRaw.z", (0f, 4f), (0.6f, -4f), (1.2f, 4f));
            });

            var waveClip = CreateClip($"{AnimFolder}/Task1_Wave.anim", false, clip =>
            {
                SetCurve(clip, "Body/ArmR", typeof(Transform), "localEulerAnglesRaw.z", (0f, 4f), (0.25f, 135f), (0.55f, 105f), (0.85f, 140f), (1.2f, 4f));
                SetCurve(clip, "Body/Head", typeof(Transform), "localEulerAnglesRaw.z", (0f, 0f), (0.4f, -10f), (0.8f, 6f), (1.2f, 0f));
            });

            var jumpClip = CreateClip($"{AnimFolder}/Task1_Jump.anim", false, clip =>
            {
                SetCurve(clip, "Body", typeof(Transform), "m_LocalPosition.y", (0f, 0f), (0.18f, -0.14f), (0.52f, 0.85f), (0.88f, 0f), (1.0f, 0f));
                SetCurve(clip, "Body/ArmL", typeof(Transform), "localEulerAnglesRaw.z", (0f, 0f), (0.52f, -125f), (1.0f, 0f));
                SetCurve(clip, "Body/ArmR", typeof(Transform), "localEulerAnglesRaw.z", (0f, 0f), (0.52f, 125f), (1.0f, 0f));
                SetCurve(clip, "Body/LegL", typeof(Transform), "localEulerAnglesRaw.z", (0f, 0f), (0.52f, 24f), (1.0f, 0f));
                SetCurve(clip, "Body/LegR", typeof(Transform), "localEulerAnglesRaw.z", (0f, 0f), (0.52f, -24f), (1.0f, 0f));
            });

            string ctrlPath = $"{AnimFolder}/Task1_Character.controller";
            if (File.Exists(ctrlPath)) AssetDatabase.DeleteAsset(ctrlPath);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            var sm = ctrl.layers[0].stateMachine;

            var sIdle = sm.AddState("Task1_Idle"); sIdle.motion = idleClip;
            var sWave = sm.AddState("Task1_Wave"); sWave.motion = waveClip;
            var sJump = sm.AddState("Task1_Jump"); sJump.motion = jumpClip;
            sm.defaultState = sIdle;

            AddAutoTransition(sIdle, sWave);
            AddAutoTransition(sWave, sJump);
            AddAutoTransition(sJump, sIdle);

            EditorUtility.SetDirty(ctrl);
            animator.runtimeAnimatorController = ctrl;
        }

        private static void BuildTask2Object()
        {
            var root = new GameObject("Task2_MonsterOrb");
            root.transform.position = new Vector3(3.5f, 0f, 0f);
            var animator = root.AddComponent<Animator>();
            root.AddComponent<Task2AnimatorDriver>();

            var vis = new GameObject("Visual");
            vis.transform.SetParent(root.transform, false);
            CreatePart(vis.transform, "Aura", Vector2.zero, new Vector2(2.2f, 2.2f), new Color(0.85f, 0.22f, 0.35f, 0.25f), ProceduralSprites.Glow, 1);
            CreatePart(vis.transform, "Core", Vector2.zero, new Vector2(1.15f, 1.15f), new Color(0.78f, 0.16f, 0.28f, 1f), ProceduralSprites.Circle, 2);
            CreatePart(vis.transform, "EyeL", new Vector2(-0.22f, 0.16f), new Vector2(0.24f, 0.24f), new Color(1f, 0.92f, 0.35f, 1f), ProceduralSprites.Circle, 3);
            CreatePart(vis.transform, "EyeR", new Vector2(0.22f, 0.16f), new Vector2(0.24f, 0.24f), new Color(1f, 0.92f, 0.35f, 1f), ProceduralSprites.Circle, 3);

            var idleClip = CreateClip($"{AnimFolder}/Task2_Idle.anim", true, clip =>
            {
                SetCurve(clip, "Visual", typeof(Transform), "m_LocalPosition.y", (0f, 0f), (0.6f, 0.16f), (1.2f, 0f));
                SetCurve(clip, "Visual", typeof(Transform), "m_LocalScale.x", (0f, 1f), (0.6f, 1.07f), (1.2f, 1f));
                SetCurve(clip, "Visual", typeof(Transform), "m_LocalScale.y", (0f, 1f), (0.6f, 1.07f), (1.2f, 1f));
            });

            var attackClip = CreateClip($"{AnimFolder}/Task2_Attack.anim", false, clip =>
            {
                SetCurve(clip, "Visual", typeof(Transform), "m_LocalPosition.x", (0f, 0f), (0.15f, 0.35f), (0.35f, -0.70f), (0.70f, 0f));
                SetCurve(clip, "Visual", typeof(Transform), "m_LocalScale.x", (0f, 1f), (0.15f, 0.85f), (0.35f, 1.38f), (0.70f, 1f));
                SetCurve(clip, "Visual", typeof(Transform), "m_LocalScale.y", (0f, 1f), (0.15f, 1.15f), (0.35f, 1.38f), (0.70f, 1f));
                AnimationUtility.SetAnimationEvents(clip, new[]
                {
                    new AnimationEvent { time = 0.35f, functionName = "OnAttackPeakEvent" }
                });
            });

            var spinClip = CreateClip($"{AnimFolder}/Task2_Spin.anim", true, clip =>
            {
                SetCurve(clip, "Visual", typeof(Transform), "localEulerAnglesRaw.z", (0f, 0f), (0.8f, 360f));
                SetCurve(clip, "Visual", typeof(Transform), "m_LocalPosition.y", (0f, 0f), (0.4f, 0.35f), (0.8f, 0f));
            });

            string ctrlPath = $"{AnimFolder}/Task2_Object.controller";
            if (File.Exists(ctrlPath)) AssetDatabase.DeleteAsset(ctrlPath);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            ctrl.AddParameter("TriggerAttack", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("IsSpinning", AnimatorControllerParameterType.Bool);

            var sm = ctrl.layers[0].stateMachine;
            var sIdle = sm.AddState("Task2_Idle"); sIdle.motion = idleClip;
            var sAttack = sm.AddState("Task2_Attack"); sAttack.motion = attackClip;
            var sSpin = sm.AddState("Task2_Spin"); sSpin.motion = spinClip;
            sm.defaultState = sIdle;

            var toAttack = sIdle.AddTransition(sAttack);
            toAttack.hasExitTime = false;
            toAttack.duration = 0.08f;
            toAttack.AddCondition(AnimatorConditionMode.If, 0f, "TriggerAttack");

            var attackBack = sAttack.AddTransition(sIdle);
            attackBack.hasExitTime = true;
            attackBack.exitTime = 0.95f;
            attackBack.duration = 0.1f;

            var toSpin = sIdle.AddTransition(sSpin);
            toSpin.hasExitTime = false;
            toSpin.duration = 0.1f;
            toSpin.AddCondition(AnimatorConditionMode.If, 0f, "IsSpinning");

            var spinBack = sSpin.AddTransition(sIdle);
            spinBack.hasExitTime = false;
            spinBack.duration = 0.1f;
            spinBack.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsSpinning");

            EditorUtility.SetDirty(ctrl);
            animator.runtimeAnimatorController = ctrl;
        }

        private static void AddAutoTransition(AnimatorState from, AnimatorState to)
        {
            var tr = from.AddTransition(to);
            tr.hasExitTime = true;
            tr.exitTime = 0.92f;
            tr.duration = 0.15f;
        }

        private static AnimationClip CreateClip(string path, bool loop, System.Action<AnimationClip> populate)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            var clip = new AnimationClip { frameRate = 60f };
            populate(clip);

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static void SetCurve(AnimationClip clip, string relativePath, System.Type type, string propertyName, params (float t, float v)[] keys)
        {
            var kfs = new Keyframe[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                kfs[i] = new Keyframe(keys[i].t, keys[i].v);
            }
            var curve = new AnimationCurve(kfs);
            clip.SetCurve(relativePath, type, propertyName, curve);
        }

        private static void CreatePart(Transform parent, string name, Vector2 pos, Vector2 scale, Color col, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = col;
            sr.sortingOrder = order;
        }
    }
}
