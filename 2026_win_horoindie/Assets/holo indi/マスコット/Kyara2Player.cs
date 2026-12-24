using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator)), DisallowMultipleComponent]
public sealed class Kyara2Player : MonoBehaviour
{
    public enum Motion { Idle, Run, Wave }
    public Motion motion;
    [Range(0, 3)] public float speed = 1f;
    public AnimationClip idle, run, wave;
    PlayableGraph graph;
    AnimationClipPlayable player;
    AnimationClip active;
    float clock;

#if UNITY_EDITOR
    void Reset()
    {
        var asset = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(gameObject);
        if (!asset) return;
        string path = UnityEditor.AssetDatabase.GetAssetPath(asset);
        foreach (var item in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (!(item is AnimationClip clip) || clip.name.StartsWith("__preview__")) continue;
            if (clip.name.EndsWith("Idle")) idle = clip;
            if (clip.name.EndsWith("Run")) run = clip;
            if (clip.name.EndsWith("Wave")) wave = clip;
        }
    }
#endif
    public void PlayIdle() => motion = Motion.Idle;
    public void PlayRun() => motion = Motion.Run;
    public void PlayWave() => motion = Motion.Wave;

    void OnEnable() { active = null; }
    void OnDisable()
    {
        if (graph.IsValid()) graph.Destroy();
        active = null;
    }

    void Update()
    {
        AnimationClip clip = motion == Motion.Run ? run : motion == Motion.Wave ? wave : idle;
        if (!clip || clip.length <= 0f) return;
        if (active != clip)
        {
            if (graph.IsValid()) graph.Destroy();
            graph = PlayableGraph.Create("Kyara2");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(graph, "Motion", GetComponent<Animator>());
            player = AnimationClipPlayable.Create(graph, clip);
            player.SetApplyFootIK(false);
            output.SetSourcePlayable(player);
            graph.Play();
            active = clip;
            clock = 0f;
        }
        player.SetTime(clock);
        graph.Evaluate(0f);
        clock = Mathf.Repeat(clock + Time.deltaTime * speed, clip.length);
    }
}
