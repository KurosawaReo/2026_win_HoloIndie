using UnityEngine;

namespace HoloCoinV2
{
    public sealed class HoloCoinV2Motion : MonoBehaviour
    {
        [Min(0)] public float amplitude = 0.035f;
        [Min(0)] public float frequency = 0.8f;
        public float yawSwing = 18f;
        public float spinDegreesPerSecond = 0f;
        public bool randomPhase = true;

        private Vector3 origin;
        private Quaternion baseRotation;
        private float phase;
        private float start;

        void Awake()
        {
            origin = transform.localPosition;
            baseRotation = transform.localRotation;
            phase = randomPhase ? Random.Range(0f, Mathf.PI * 2f) : 0f;
        }

        void OnEnable() { start = Time.time; }

        void Update()
        {
            float t = Time.time - start;
            float y = amplitude * Mathf.Sin(t * frequency * Mathf.PI * 2f + phase);
            float yaw = yawSwing * Mathf.Sin(t * 2f + phase) + spinDegreesPerSecond * t;
            transform.localPosition = origin + Vector3.up * y;
            transform.localRotation = baseRotation * Quaternion.Euler(0f,yaw,0f);
        }

        void OnDisable()
        {
            transform.localPosition = origin;
            transform.localRotation = baseRotation;
        }
    }
}
