using UnityEngine;

public sealed class FanCrowdLiteWave : MonoBehaviour
{
    public Transform[] pivots;
    [Range(0,45)] public float degrees = 18;
    [Range(0,240)] public float bpm = 120;
    void Update()
    {
        if (pivots == null) return;
        for (int i=0; i<pivots.Length; ++i)
        {
            if (!pivots[i]) continue;
            float angle = degrees * Mathf.Sin(Time.time * bpm * Mathf.PI / 60f + i*0.85f);
            pivots[i].localRotation = Quaternion.Euler(12,0,angle + (i%2==0 ? 12 : -12));
        }
    }
}
