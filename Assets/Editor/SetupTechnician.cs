using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;

public class SetupTechnician : MonoBehaviour
{
    [MenuItem("Tools/Setup Technician")]
    static void Setup()
    {
        string fbxPath = "Assets/Models/technician-getting-hit.fbx";
        string textureFolder = "Assets/Models/Textures";
        
        // Create texture folder if needed
        if (!AssetDatabase.IsValidFolder(textureFolder))
            AssetDatabase.CreateFolder("Assets/Models", "Textures");
        
        // Extract textures from FBX
        ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if (importer != null)
        {
            // Extract textures
            importer.ExtractTextures(textureFolder);
            AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("Textures extracted to: " + textureFolder);
            
            // Extract materials
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnTextureName, ModelImporterMaterialSearch.Local);
            AssetDatabase.WriteImportSettingsIfDirty(fbxPath);
        }
        
        // Load the FBX and get animation clip
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
        AnimationClip clip = null;
        
        foreach (var asset in assets)
        {
            if (asset is AnimationClip c && !c.name.StartsWith("__preview__"))
            {
                clip = c;
                Debug.Log("Found animation: " + c.name);
                break;
            }
        }
        
        // Create/update Animator Controller
        string controllerPath = "Assets/Animations/TechnicianController.controller";
        AnimatorController controller;
        
        if (File.Exists(controllerPath))
            controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        else
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        
        if (clip != null && controller.layers[0].stateMachine.states.Length == 0)
        {
            var state = controller.layers[0].stateMachine.AddState("GettingHit");
            state.motion = clip;
            
            // Set loop
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }
        
        // Instantiate in scene
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        instance.name = "Technician";
        instance.transform.position = Vector3.zero;
        instance.transform.rotation = Quaternion.Euler(0, 180, 0);
        instance.transform.localScale = Vector3.one * 200;
        
        // Add Animator with controller
        Animator animator = instance.GetComponent<Animator>();
        if (animator == null)
            animator = instance.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        
        EditorUtility.SetDirty(instance);
        AssetDatabase.SaveAssets();
        
        Debug.Log("Technician setup complete!");
    }
}
