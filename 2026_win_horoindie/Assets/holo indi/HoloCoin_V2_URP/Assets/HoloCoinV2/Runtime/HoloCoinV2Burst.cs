using UnityEngine;

namespace HoloCoinV2
{
    public sealed class HoloCoinV2Burst : MonoBehaviour
    {
        public Renderer[] renderers;
        [Min(0.05f)] public float duration = 0.42f;
        [Min(1f)] public float expansion = 2.5f;
        float elapsed;
        Vector3 initialScale;
        MaterialPropertyBlock block;
        static readonly int FadeID = Shader.PropertyToID("_Fade");

        void Awake()
        {

            block = new MaterialPropertyBlock();
            if (renderers == null || renderers.Length == 0)
                renderers = GetComponentsInChildren<Renderer>(true);
        }

        void Start() { initialScale = transform.localScale; }

        void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(duration,0.05f));
            float ease = 1f - (1f-t)*(1f-t);
            transform.localScale = initialScale * Mathf.Lerp(0.65f,expansion,ease);
            foreach (var r in renderers)
            {
                if (!r) continue;
                r.GetPropertyBlock(block);
                block.SetFloat(FadeID,(1f-t)*(1f-t));
                r.SetPropertyBlock(block);
            }
            if (t >= 1f) Destroy(gameObject);
        }
    }
}
