using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class AnimatorSetup
{
    [MenuItem("Tools/Rhino Runner/Setup Animator Controller")]
    public static void SetupController()
    {
        string path = "Assets/Rhino/Rhino.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);

        if (controller == null)
        {
            Debug.LogError("Could not find Animator Controller at " + path);
            return;
        }

        // Clear existing parameters
        AnimatorControllerParameter[] parameters = controller.parameters;
        foreach (var p in parameters)
        {
            controller.RemoveParameter(p);
        }

        // Add new parameters
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float); // 0 = Idle, 0.5 = Walk, 1 = Run
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("GetHit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Shout", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

        // Clear existing AnyState transitions
        AnimatorStateTransition[] anyTransitions = stateMachine.anyStateTransitions;
        foreach (var t in anyTransitions)
        {
            stateMachine.RemoveAnyStateTransition(t);
        }

        AnimatorState deadState = null;
        AnimatorState getHitState = null;
        AnimatorState shoutState = null;

        // Clean up state machine and find existing states
        foreach (var childState in stateMachine.states)
        {
            string stateName = childState.state.name;
            if (stateName == "Dead") deadState = childState.state;
            else if (stateName == "Get_Hit") getHitState = childState.state;
            else if (stateName == "shout") shoutState = childState.state;
            
            // We will replace Idle and Run with a Locomotion BlendTree
            
            childState.state.transitions = new AnimatorStateTransition[0];
        }

        // Create Locomotion BlendTree
        BlendTree locomotionBlendTree;
        AnimatorState locomotionState = controller.CreateBlendTreeInController("Locomotion", out locomotionBlendTree);
        locomotionBlendTree.blendType = BlendTreeType.Simple1D;
        locomotionBlendTree.blendParameter = "Speed";
        
        // Load clips
        AnimationClip idleClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Rhino/Animation/Rhino@Idle.FBX");
        AnimationClip walkClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Rhino/Animation/Rhino@Walk.FBX");
        AnimationClip runClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Rhino/Animation/Rhino@Run.FBX");

        if (idleClip != null) locomotionBlendTree.AddChild(idleClip, 0f);
        if (walkClip != null) locomotionBlendTree.AddChild(walkClip, 0.5f);
        if (runClip != null) locomotionBlendTree.AddChild(runClip, 1f);

        // Set default state
        stateMachine.defaultState = locomotionState;

        // --- Transitions ---
        if (deadState != null)
        {
            AnimatorStateTransition anyToDead = stateMachine.AddAnyStateTransition(deadState);
            anyToDead.AddCondition(AnimatorConditionMode.If, 0, "Die");
            anyToDead.hasExitTime = false;
            anyToDead.duration = 0.1f;
            anyToDead.canTransitionToSelf = false;
        }

        if (getHitState != null)
        {
            AnimatorStateTransition anyToGetHit = stateMachine.AddAnyStateTransition(getHitState);
            anyToGetHit.AddCondition(AnimatorConditionMode.If, 0, "GetHit");
            anyToGetHit.hasExitTime = false;
            anyToGetHit.duration = 0.1f;
            anyToGetHit.canTransitionToSelf = false;

            // Optional: return to locomotion after hit
            AnimatorStateTransition hitToLoco = getHitState.AddTransition(locomotionState);
            hitToLoco.hasExitTime = true;
            hitToLoco.exitTime = 1f;
            hitToLoco.duration = 0.2f;
        }

        if (shoutState != null)
        {
            AnimatorStateTransition anyToShout = stateMachine.AddAnyStateTransition(shoutState);
            anyToShout.AddCondition(AnimatorConditionMode.If, 0, "Shout");
            anyToShout.hasExitTime = false;
            anyToShout.duration = 0.1f;
            anyToShout.canTransitionToSelf = false;

            AnimatorStateTransition shoutToLoco = shoutState.AddTransition(locomotionState);
            shoutToLoco.hasExitTime = true;
            shoutToLoco.exitTime = 1f;
            shoutToLoco.duration = 0.25f;
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        Debug.Log("Animator Controller setup complete with BlendTree.");
    }
}
