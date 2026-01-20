using UnityEngine;

public class LoopAnimation : MonoBehaviour
{
    private Animation anim;
    
    void Start()
    {
        SetupAnimation();
    }
    
    void SetupAnimation()
    {
        // Get or add Animation component
        anim = GetComponent<Animation>();
        if (anim == null)
            anim = gameObject.AddComponent<Animation>();
        
        // Find animation clip from all loaded clips
        AnimationClip[] clips = Resources.FindObjectsOfTypeAll<AnimationClip>();
        
        foreach (var clip in clips)
        {
            // Skip Unity's internal preview clips
            if (clip.name.StartsWith("__preview__")) continue;
            if (clip.hideFlags != HideFlags.None) continue;
            
            Debug.Log("Found clip: " + clip.name);
            
            // Use this clip
            clip.legacy = true;
            clip.wrapMode = WrapMode.Loop;
            
            anim.AddClip(clip, clip.name);
            anim.clip = clip;
            anim.wrapMode = WrapMode.Loop;
            anim.Play();
            
            Debug.Log("Playing: " + clip.name);
            return;
        }
        
        Debug.LogWarning("No animation clip found to play!");
    }
}
