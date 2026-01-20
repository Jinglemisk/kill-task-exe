// Force recompile 2026-01-18
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class SetupAnimation
{
    [MenuItem("Tools/Setup Technician")]
    static void Setup()
    {
        string fbxPath = "Assets/Models/technician-getting-hit.fbx";

        // First extract textures
        string textureFolder = "Assets/Models/Textures";
        if (!AssetDatabase.IsValidFolder(textureFolder))
            AssetDatabase.CreateFolder("Assets/Models", "Textures");

        ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if (importer != null)
        {
            importer.ExtractTextures(textureFolder);
            AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("Textures extracted to " + textureFolder);
        }

        // Load the FBX and get the animation clip
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);

        AnimationClip clip = null;
        foreach (var asset in assets)
        {
            if (asset is AnimationClip c && !c.name.StartsWith("__preview__"))
            {
                clip = c;
                Debug.Log("Found animation clip: " + c.name);
                break;
            }
        }

        if (clip == null)
        {
            Debug.LogError("No animation clip found in FBX!");
            return;
        }

        // Create Animator Controller
        string controllerPath = "Assets/Animations/TechnicianController.controller";

        // Create Animations folder if needed
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");

        // Delete old controller if exists
        if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath) != null)
            AssetDatabase.DeleteAsset(controllerPath);

        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        // Add the animation state
        var rootStateMachine = controller.layers[0].stateMachine;
        var state = rootStateMachine.AddState("GettingHit");
        state.motion = clip;

        // Make it loop
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        // Find Technician and assign the controller
        var technician = GameObject.Find("Technician");
        if (technician != null)
        {
            var animator = technician.GetComponent<Animator>();
            if (animator == null)
                animator = technician.AddComponent<Animator>();

            animator.runtimeAnimatorController = controller;
            Debug.Log("Animation setup complete! Controller assigned to Technician.");

            EditorUtility.SetDirty(technician);
        }
        else
        {
            Debug.LogWarning("Technician GameObject not found in scene!");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
