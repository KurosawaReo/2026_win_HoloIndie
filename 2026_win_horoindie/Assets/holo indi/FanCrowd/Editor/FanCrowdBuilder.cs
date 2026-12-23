using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static class FanCrowdBuilder
{
    [MenuItem("Tools/Fan Crowd/Create Obstacle")]
    static void Create()
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        var glow = Shader.Find("FanCrowd/Penlight");
        if (!lit || !glow) { Debug.LogError("URP Lit or FanCrowd/Penlight shader missing."); return; }
        string folder = AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder("Assets",
            "FanMaterials_" + System.Guid.NewGuid().ToString("N").Substring(0,8)));
        Material Mat(string name, string hex, float phase = -1)
        {
            var m = new Material(phase<0 ? lit : glow);
            ColorUtility.TryParseHtmlString("#"+hex,out Color c);
            m.SetColor(phase<0 ? "_BaseColor" : "_Tint",c);
            if (phase>=0) m.SetFloat("_Phase",phase);
            else m.SetFloat("_Smoothness",0.12f);
            AssetDatabase.CreateAsset(m,folder+"/"+name+".mat");
            return m;
        }
        var body = Mat("Body","8290A5");
        var head = Mat("Head","BCCAD6");
        var dark = Mat("Ink","30304B");
        var colors = new[]{Mat("Pink","FF3399",0), Mat("Mint","20FFCB",.25f),
            Mat("Lilac","A359FF",.5f),Mat("Gold","FFBA20",.75f)};
        var root = new GameObject("FanCrowd");
        Transform Part(Transform parent, string name, Vector3 pos, Vector3 scale, Material m, PrimitiveType type=PrimitiveType.Sphere)
        {
            var g = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.name = name;
            g.transform.SetParent(parent,false);
            g.transform.localPosition = pos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g.transform;
        }
        var sticks = new List<Transform>();
        int[] count = {5,6,4};
        for (int r=0;r<3;r++)
        for (int j=0;j<count[r];j++)
        {
            float x = (j-(count[r]-1)*.5f)*.51f;
            float y = .52f + r*.105f + .045f*Mathf.Sin(j*4+r);
            float z = (r-1)*.44f;
            Vector3 p = new Vector3(x,y,z);
            Part(root.transform,"Body",new Vector3(x,y*.45f,z),new Vector3(.61f,y*.95f,.61f),body);
            Part(root.transform,"Head",p,new Vector3(.52f,.51f,.52f),head);
            if (r==0)
            for (int s=-1;s<=1;s+=2)
                Part(root.transform,"Eye",p+new Vector3(.082f*s,.081f,-.229f),new Vector3(.039f,.078f,.045f),dark);
            if (j%2!=r%2) continue;
            var pivot = new GameObject("Grip").transform;
            pivot.SetParent(root.transform,false);
            pivot.localPosition = p+new Vector3(j%4<2 ? -.23f : .23f,.05f,-.16f);
            pivot.localRotation = Quaternion.Euler(-12,0,sticks.Count%2==0 ? 12 : -12);
            Part(pivot,"Handle",Vector3.up*.075f,new Vector3(.077f,.075f,.077f),dark,PrimitiveType.Cylinder);
            Part(pivot,"Tube",Vector3.up*.365f,new Vector3(.09f,.215f,.09f),colors[sticks.Count%4],PrimitiveType.Cylinder);
            sticks.Add(pivot);
        }
        root.AddComponent<FanWave>().pivots = sticks.ToArray();
        var box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0,.435f,0);
        box.size = new Vector3(2.88f,.87f,1.32f);
        Undo.RegisterCreatedObjectUndo(root,"Create Fan Crowd");
        Selection.activeGameObject = root;
    }
}
