using EFT;
using UnityEditor;
using UnityEngine;

// The client's sound assets carry no CreateAssetMenu, so their Assets/Create entries are added here
public static class CreateAssetMenus
{
    [MenuItem("Assets/Create/ScriptableObjects/TarkovCustomVoices/Voice", priority = 1)]
    private static void CreateVoice() => Create<Voice>("Voice.asset");

    [MenuItem("Assets/Create/ScriptableObjects/TarkovCustomVoices/TagBank", priority = 1)]
    private static void CreateTagBank() => Create<TagBank>("TagBank.asset");

    [MenuItem("Assets/Create/Sound Bank")]
    private static void CreateSoundBank() => Create<SoundBank>("New Sound Bank.asset");

    [MenuItem("Assets/Create/Distance Blend Options")]
    private static void CreateDistanceBlendOptions() => Create<DistanceBlendOptions>("New Distance Blend Options.asset");

    private static void Create<T>(string fileName) where T : ScriptableObject =>
        ProjectWindowUtil.CreateAsset(ScriptableObject.CreateInstance<T>(), fileName);
}
