using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class ExtractAndSetup
{
    [MenuItem("Tools/Extract Technician Textures")]
    static void ExtractTextures()
    {
        string fbxPath = "Assets/Models/technician-getting-hit.fbx";
        string textureFolder = "Assets/Models/Textures";
        
        if (!AssetDatabase.IsValidFolder(textureFolder))
            AssetDatabase.CreateFolder("Assets/Models", "Textures");
        
        ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if (importer != null)
        {
            importer.ExtractTextures(textureFolder);
            AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("Textures extracted!");
        }
    }
    
    [MenuItem("Tools/Setup Technician Animator")]
    static void SetupAnimator()
    {
        string fbxPath = "Assets/Models/technician-getting-hit.fbx";
        
        // Find animation clip
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
        AnimationClip clip = null;
        foreach (var asset in assets)
        {
            if (asset is AnimationClip c && !c.name.StartsWith("__preview__"))
            {
                clip = c;
                Debug.Log("Found clip: " + c.name);
                break;
            }
        }
        
        if (clip == null)
        {
            Debug.LogError("No clip found!");
            return;
        }
        
        // Set loop
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        
        // Create controller
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");
            
        string controllerPath = "Assets/Animations/TechnicianController.controller";
        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var state = controller.layers[0].stateMachine.AddState("Hit");
        state.motion = clip;
        
        // Find and assign to Technician
        var tech = GameObject.Find("Technician");
        if (tech != null)
        {
            var animator = tech.GetComponent<Animator>();
            if (animator == null)
                animator = tech.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            EditorUtility.SetDirty(tech);
            Debug.Log("Animator assigned to Technician!");
        }
        
        AssetDatabase.SaveAssets();
    }
}
