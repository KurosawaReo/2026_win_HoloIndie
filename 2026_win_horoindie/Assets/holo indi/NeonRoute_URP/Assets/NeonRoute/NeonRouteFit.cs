using UnityEngine;

namespace HoloStageRoad
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(MeshRenderer),typeof(MeshFilter))]
    public sealed class NeonRouteFit : MonoBehaviour
    {
        static readonly int Center = Shader.PropertyToID("_CenterOS");
        static readonly int Extent = Shader.PropertyToID("_ExtentOS");
        MaterialPropertyBlock properties;
        void OnEnable() { Fit(); }

        [ContextMenu("Fit To Mesh")]
        public void Fit()
        {
            Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
            if (!mesh) { Debug.LogWarning("NeonRoute: Mesh Filter にメッシュがありません。",this); return; }
            Apply(mesh.bounds.center, mesh.bounds.extents);
        }

        void Apply(Vector3 center, Vector3 extent)
        {
            var target = GetComponent<MeshRenderer>();
            if (!target) return;
            if (properties == null) properties = new MaterialPropertyBlock();
            target.GetPropertyBlock(properties);
            properties.SetVector(Center, new Vector4(center.x,center.y,center.z,0));
            properties.SetVector(Extent, new Vector4(extent.x,extent.y,extent.z,0));
            target.SetPropertyBlock(properties);
        }

        void OnDisable()
        {
            var target = GetComponent<MeshRenderer>();
            if (!target) return;
            foreach (var material in target.sharedMaterials)
            {
                if (!material || !material.HasProperty(Center) || !material.HasProperty(Extent)) continue;
                Apply(material.GetVector(Center),material.GetVector(Extent));
                break;
            }
        }
    }
}
