using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Callbacks;

public class AutoSetupTechnician
{
    [DidReloadScripts]
    static void OnScriptsReloaded()
    {
        Debug.Log("AutoSetup: Scripts reloaded, running setup...");
        EditorApplication.delayCall += RunSetup;
    }

    static void RunSetup()
    {
        // Check if Technician exists and needs setup
        var technician = GameObject.Find("Technician");
        if (technician == null)
        {
            Debug.Log("AutoSetup: Technician not found, skipping.");
            return;
        }

        var animator = technician.GetComponent<Animator>();
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            Debug.Log("AutoSetup: Technician already has controller, skipping.");
            return;
        }

        Debug.Log("AutoSetup: Setting up Technician animation...");

        string fbxPath = "Assets/Models/technician-getting-hit.fbx";

        // Extract textures
        string textureFolder = "Assets/Models/Textures";
        if (!AssetDatabase.IsValidFolder(textureFolder))
            AssetDatabase.CreateFolder("Assets/Models", "Textures");

        ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if (importer != null)
        {
            importer.ExtractTextures(textureFolder);
            AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("AutoSetup: Textures extracted to " + textureFolder);
        }

        // Load animation clips from FBX
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
        AnimationClip clip = null;
        foreach (var asset in assets)
        {
            if (asset is AnimationClip c && !c.name.StartsWith("__preview__"))
            {
                clip = c;
                Debug.Log("AutoSetup: Found animation clip: " + c.name);
                break;
            }
        }

        if (clip == null)
        {
            Debug.LogError("AutoSetup: No animation clip found in FBX!");
            return;
        }

        // Create Animations folder if needed
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");

        // Create Animator Controller
        string controllerPath = "Assets/Animations/TechnicianController.controller";
        if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath) != null)
            AssetDatabase.DeleteAsset(controllerPath);

        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var rootStateMachine = controller.layers[0].stateMachine;
        var state = rootStateMachine.AddState("GettingHit");
        state.motion = clip;

        // Make it loop
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        // Assign to Technician
        if (animator == null)
            animator = technician.AddComponent<Animator>();

        animator.runtimeAnimatorController = controller;
        Debug.Log("AutoSetup: Animation setup complete! Controller assigned to Technician.");

        EditorUtility.SetDirty(technician);
        AssetDatabase.SaveAssets();
    }
}
