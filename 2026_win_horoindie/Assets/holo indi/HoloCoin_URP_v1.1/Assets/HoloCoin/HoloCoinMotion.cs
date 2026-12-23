using UnityEngine;

public sealed class HoloCoinMotion : MonoBehaviour
{
    public float lift = 0.045f;
    public float cyclesPerSecond = 0.65f;
    public float yawDegrees = 22f;
    public float spinDegreesPerSecond = 0f;
    Vector3 origin;
    Quaternion initial;
    float phase;
    void Awake()
    {
        origin = transform.localPosition;
        initial = transform.localRotation;
        phase = Random.value * 6.283185f;
    }
    void Update()
    {
        float t = Time.time;
        transform.localPosition = origin + Vector3.up * (lift * Mathf.Sin(t * cyclesPerSecond * 6.283185f + phase));
        transform.localRotation = initial * Quaternion.Euler(0, yawDegrees * Mathf.Sin(t*1.6f + phase) + spinDegreesPerSecond*t, 0);
    }
}
