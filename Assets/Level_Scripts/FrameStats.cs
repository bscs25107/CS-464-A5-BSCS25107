using System.Text;
using TMPro;
using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;
    readonly StringBuilder sb = new StringBuilder(128);

    float nextUpdate;
    float sumMs;
    float worstMs;
    int frames;

    void Awake()
    {
        // Sirf development build (aur editor) mein dikhao
        if (!Debug.isDebugBuild) gameObject.SetActive(false);
    }

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        float ms = Time.unscaledDeltaTime * 1000f;
        sumMs += ms;
        frames++;
        if (ms > worstMs) worstMs = ms;

        if (Time.unscaledTime < nextUpdate) return;
        nextUpdate = Time.unscaledTime + 0.25f;          // chaar baar a second

        sb.Clear();
        sb.Append("Frame ").Append((sumMs / frames).ToString("F1")).Append(" ms (worst ").Append(worstMs.ToString("F1")).Append(")\n");
        sb.Append("Batches ").Append(batches.LastValue).Append('\n');
        sb.Append("GC ").Append(gcAlloc.LastValue).Append(" B");
        label.SetText(sb);

        sumMs = 0f; worstMs = 0f; frames = 0;
    }
}