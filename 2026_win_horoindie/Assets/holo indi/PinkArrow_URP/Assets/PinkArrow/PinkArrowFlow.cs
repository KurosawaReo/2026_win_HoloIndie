using UnityEngine;

namespace PinkArrow
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class PinkArrowFlow : MonoBehaviour
    {
        public enum Direction { Auto, X, Y, Z }
        public Direction axis = Direction.Auto;
        public bool reverse;
        [Tooltip("0 = smooth sweep. 4 = four equal sections.")]
        [Range(0,16)] public int steps = 4;
        [Tooltip("Only renderers using PinkArrow/Hologram are controlled.")]
        public MeshRenderer[] targets;
        static readonly int Center = Shader.PropertyToID("_Center");
        static readonly int Row = Shader.PropertyToID("_Row");
        static readonly int Steps = Shader.PropertyToID("_Steps");
        static readonly int Reverse = Shader.PropertyToID("_Reverse");
        bool dirty;
        MaterialPropertyBlock block;
        void OnEnable() { dirty = true; }
        void OnValidate() { dirty = true; }
        void OnDidApplyAnimationProperties() { dirty = true; }
        void Update() { if (dirty) Refresh(); }

        [ContextMenu("Refresh Flow")]
        public void Refresh()
        {
            dirty = false;
            if (targets == null || targets.Length == 0) return;
            if (block == null) block = new MaterialPropertyBlock();
            Bounds all = new Bounds();
            bool started = false;
            Matrix4x4 inverse = transform.worldToLocalMatrix;
            foreach (var r in targets)
            {
                if (!r) continue;
                Matrix4x4 m = inverse * r.transform.localToWorldMatrix;
                Bounds b = r.localBounds;
                for (int j=0; j<8; j++)
                {
                    Vector3 v = m.MultiplyPoint3x4(new Vector3(
                        (j&1)==0 ? b.min.x : b.max.x,
                        (j&2)==0 ? b.min.y : b.max.y,
                        (j&4)==0 ? b.min.z : b.max.z));
                    if (!started) { all = new Bounds(v,Vector3.zero); started=true; }
                    else all.Encapsulate(v);
                }
            }
            if (!started) return;
            Vector3 size = all.size;
            int k = axis == Direction.Auto ?
                (size.z >= size.x && size.z >= size.y ? 2 : size.x >= size.y ? 0 : 1) : (int)axis-1;
            float span = size[k];
            if (span < 0.000001f)
            {
                Debug.LogWarning("PinkArrow: 選択した軸に長さがありません。Axis を変更してください。",this);
                return;
            }
            foreach (var r in targets)
            {
                if (!r) continue;
                var mat = r.sharedMaterial;
                if (!mat || !mat.shader || mat.shader.name!="PinkArrow/Hologram") continue;
                Matrix4x4 m = inverse * r.transform.localToWorldMatrix;
                Vector4 row = m.GetRow(k);
                row.w -= all.min[k];
                r.GetPropertyBlock(block);
                block.SetVector(Row,row/span);
                float pos = -1f;
                if (steps > 0 && targets.Length == steps)
                {
                    float center = m.MultiplyPoint3x4(r.localBounds.center)[k];
                    int rank = 0;
                    foreach (var other in targets)
                        if (other && (inverse * other.transform.localToWorldMatrix).MultiplyPoint3x4(other.localBounds.center)[k] < center) rank++;
                    pos = (rank + 0.5f) / steps;
                }
                block.SetFloat(Center,pos);
                block.SetFloat(Steps,steps);
                block.SetFloat(Reverse,reverse ? 1f : 0f);
                r.SetPropertyBlock(block);
            }
        }
    }
}
