using UnityEngine;

namespace HoloStageRoad
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class NeonSideEQ : MonoBehaviour
    {
        [Tooltip("Left and right ring MeshRenderers. Empty = search below this object.")]
        public MeshRenderer[] panels;
        [Tooltip("Optional. Leave empty for simulated animation.")]
        public AudioSource music;
        [Min(0)] public float gain = 38f;
        [Min(0.01f)] public float attack = 0.045f;
        [Min(0.01f)] public float release = 0.19f;
        static readonly int Center = Shader.PropertyToID("_Origin");
        static readonly int Size = Shader.PropertyToID("_Half");
        static readonly int Live = Shader.PropertyToID("_Live");
        static readonly int[] Bands = { Shader.PropertyToID("_BandA"),Shader.PropertyToID("_BandB"),
            Shader.PropertyToID("_BandC"),Shader.PropertyToID("_BandD") };
        readonly float[] spectrum = new float[1024];
        readonly Vector4[] values = new Vector4[4];
        MaterialPropertyBlock block;
        bool refresh, wasLive;
        MeshRenderer[] active;
        void OnEnable() { refresh=true; }
        void OnValidate() { refresh=true; }
        [ContextMenu("Refresh Panels")]
        public void RefreshPanels() { refresh=true; }
        void OnDisable()
        {
            if (active!=null) Apply(false,true);
            active=null;
            wasLive=false;
        }
        void LateUpdate()
        {
            bool live=Application.isPlaying && music!=null;
            if (refresh)
            {
                if (active!=null) Apply(false,true);
                active=panels==null || panels.Length==0 ? GetComponentsInChildren<MeshRenderer>(true) : (MeshRenderer[])panels.Clone();
                refresh=false;
            }
            else if (!live && !wasLive) return;
            if (live) Analyze();
            Apply(live,false);
            wasLive=live;
        }
        void Analyze()
        {
            bool playing=music.isPlaying;
            if (playing) music.GetSpectrumData(spectrum,0,FFTWindow.BlackmanHarris);
            float hz=Mathf.Max(1,AudioSettings.outputSampleRate)/(2f*spectrum.Length);
            int lo=1;
            for (int j=0;j<16;j++)
            {
                int hi=Mathf.Clamp(Mathf.RoundToInt(45f*Mathf.Pow(300f,(j+1)/16f)/hz),lo+1,spectrum.Length-15+j);
                float peak=0;
                if (playing) for (int k=lo;k<hi;k++) peak=Mathf.Max(peak,spectrum[k]);
                lo=hi;
                float level=Mathf.Clamp01(Mathf.Sqrt(peak*gain*(1f+j*0.09f)));
                float old=values[j/4][j%4];
                float seconds=Mathf.Max(0.01f,level>old ? attack : release);
                values[j/4][j%4]=Mathf.Lerp(old,level,1f-Mathf.Exp(-Time.unscaledDeltaTime/seconds));
            }
        }
        void Apply(bool live,bool reset)
        {
            if (block==null) block=new MaterialPropertyBlock();
            foreach (var r in active)
            {
                if (!r) continue;
                var m=r.sharedMaterial;
                if (!m || !m.shader || m.shader.name!="HoloStage/SideEqualizer") continue;
                var b=r.localBounds;
                var c=b.center;
                var e=b.extents;
                r.GetPropertyBlock(block);
                block.SetVector(Center,reset ? m.GetVector(Center) : new Vector4(c.x,c.y,c.z,0));
                block.SetVector(Size,reset ? m.GetVector(Size) : new Vector4(e.x,e.y,e.z,0));
                block.SetFloat(Live,live ? 1f : 0f);
                if (live) for(int j=0;j<4;j++) block.SetVector(Bands[j],values[j]);
                r.SetPropertyBlock(block);
            }
        }
    }
}
