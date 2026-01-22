#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class SetupEnemyAnimatorController
{
    const string ControllerPath = "Assets/Animation Controller.controller";
    const string PunchLeftPath = "Assets/Blink/Art/Animations/Animations_Starter_Pack/Combat/PunchLeft.fbx";
    const string PunchRightPath = "Assets/Blink/Art/Animations/Animations_Starter_Pack/Combat/PunchRight.fbx";
    const string DeathPath = "Assets/Blink/Art/Animations/Animations_Starter_Pack/Combat/Death.fbx";
    const string HitPath = "Assets/DoubleL/Hit/InPlace/Hit_F_1_InPlace.fbx";
    const string IdleCombatPath = "Assets/Blink/Art/Animations/Animations_Starter_Pack/Combat/IdleCombat.fbx";

    [MenuItem("Tools/El Projecto/Setup Enemy Animator Controller")]
    static void SetupEnemyController()
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogError($"Enemy Animator setup: controller not found at {ControllerPath}.");
            return;
        }

        if (controller.layers == null || controller.layers.Length == 0)
        {
            Debug.LogError("Enemy Animator setup: controller has no layers.");
            return;
        }

        AnimatorControllerLayer layer = controller.layers[0];
        AnimatorStateMachine stateMachine = layer.stateMachine;

        EnsureParameter(controller, "IsMoving", AnimatorControllerParameterType.Bool);
        EnsureParameter(controller, "AttackLeft", AnimatorControllerParameterType.Trigger);
        EnsureParameter(controller, "AttackRight", AnimatorControllerParameterType.Trigger);
        EnsureParameter(controller, "Attack", AnimatorControllerParameterType.Trigger);
        EnsureParameter(controller, "Hit", AnimatorControllerParameterType.Trigger);
        EnsureParameter(controller, "Die", AnimatorControllerParameterType.Trigger);

        AnimationClip punchLeft = LoadClip(PunchLeftPath);
        AnimationClip punchRight = LoadClip(PunchRightPath);
        AnimationClip hit = LoadClip(HitPath);
        AnimationClip death = LoadClip(DeathPath);
        AnimationClip idleCombat = LoadClip(IdleCombatPath);

        AnimatorState attackLeftState = EnsureState(stateMachine, "AttackLeft", punchLeft);
        AnimatorState attackRightState = EnsureState(stateMachine, "AttackRight", punchRight);
        AnimatorState hitState = EnsureState(stateMachine, "Hit", hit);
        AnimatorState deathState = EnsureState(stateMachine, "Die", death);

        EnsureAnyStateTransition(stateMachine, attackLeftState, "AttackLeft");
        EnsureAnyStateTransition(stateMachine, attackRightState, "AttackRight");
        EnsureAnyStateTransition(stateMachine, hitState, "Hit");
        EnsureAnyStateTransition(stateMachine, deathState, "Die");

        AnimatorState defaultState = stateMachine.defaultState ?? stateMachine.states.FirstOrDefault().state;
        if (defaultState != null)
        {
            EnsureExitTransition(attackLeftState, defaultState);
            EnsureExitTransition(attackRightState, defaultState);
            EnsureExitTransition(hitState, defaultState);
        }

        if (idleCombat != null)
            EnsureLocomotionIdle(controller, idleCombat);

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("Enemy Animator setup: controller updated.");
    }

    static void EnsureParameter(AnimatorController controller, string name, AnimatorControllerParameterType type)
    {
        if (controller.parameters.Any(p => p.name == name && p.type == type))
            return;

        AnimatorControllerParameter parameter = new AnimatorControllerParameter
        {
            name = name,
            type = type
        };
        controller.AddParameter(parameter);
    }

    static AnimatorState EnsureState(AnimatorStateMachine stateMachine, string name, AnimationClip clip)
    {
        AnimatorState state = stateMachine.states.Select(s => s.state).FirstOrDefault(s => s.name == name);
        if (state == null)
            state = stateMachine.AddState(name);

        if (clip != null)
            state.motion = clip;

        return state;
    }

    static void EnsureAnyStateTransition(AnimatorStateMachine stateMachine, AnimatorState target, string trigger)
    {
        if (target == null)
            return;

        foreach (AnimatorStateTransition transition in stateMachine.anyStateTransitions)
        {
            if (transition.destinationState == target && HasTriggerCondition(transition, trigger))
                return;
        }

        AnimatorStateTransition newTransition = stateMachine.AddAnyStateTransition(target);
        newTransition.hasExitTime = false;
        newTransition.hasFixedDuration = true;
        newTransition.duration = 0.05f;
        newTransition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
    }

    static void EnsureExitTransition(AnimatorState from, AnimatorState to)
    {
        if (from == null || to == null)
            return;

        foreach (AnimatorStateTransition transition in from.transitions)
        {
            if (transition.destinationState == to && transition.conditions.Length == 0)
                return;
        }

        AnimatorStateTransition newTransition = from.AddTransition(to);
        newTransition.hasExitTime = true;
        newTransition.exitTime = 0.9f;
        newTransition.hasFixedDuration = true;
        newTransition.duration = 0.05f;
    }

    static bool HasTriggerCondition(AnimatorStateTransition transition, string trigger)
    {
        for (int i = 0; i < transition.conditions.Length; i++)
        {
            if (transition.conditions[i].parameter == trigger)
                return true;
        }

        return false;
    }

    static AnimationClip LoadClip(string path)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip != null)
            return clip;

        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        for (int i = 0; i < assets.Length; i++)
        {
            AnimationClip candidate = assets[i] as AnimationClip;
            if (candidate != null && !candidate.name.Contains("__preview__"))
                return candidate;
        }

        Debug.LogWarning($"Enemy Animator setup: animation clip not found at {path}.");
        return null;
    }

    static void EnsureLocomotionIdle(AnimatorController controller, AnimationClip idleClip)
    {
        if (controller == null || idleClip == null)
            return;

        AnimatorState locomotionState = null;
        foreach (AnimatorControllerLayer layer in controller.layers)
        {
            locomotionState = FindStateRecursive(layer.stateMachine, "Locomotion");
            if (locomotionState != null)
                break;
        }

        if (locomotionState == null)
        {
            Debug.LogWarning("Enemy Animator setup: Locomotion state not found.");
            return;
        }

        BlendTree blendTree = locomotionState.motion as BlendTree;
        if (blendTree == null)
        {
            Debug.LogWarning("Enemy Animator setup: Locomotion state is not a BlendTree.");
            return;
        }

        ChildMotion[] children = blendTree.children;
        int bestIndex = -1;
        float bestScore = float.MaxValue;
        for (int i = 0; i < children.Length; i++)
        {
            float score = children[i].position.sqrMagnitude;
            if (score < bestScore)
            {
                bestScore = score;
                bestIndex = i;
            }
        }

        if (bestIndex < 0)
            return;

        children[bestIndex].motion = idleClip;
        blendTree.children = children;
        EditorUtility.SetDirty(blendTree);
    }

    static AnimatorState FindStateRecursive(AnimatorStateMachine stateMachine, string stateName)
    {
        if (stateMachine == null)
            return null;

        foreach (ChildAnimatorState child in stateMachine.states)
        {
            if (child.state != null && child.state.name == stateName)
                return child.state;
        }

        foreach (ChildAnimatorStateMachine childMachine in stateMachine.stateMachines)
        {
            AnimatorState found = FindStateRecursive(childMachine.stateMachine, stateName);
            if (found != null)
                return found;
        }

        return null;
    }
}
#endif
