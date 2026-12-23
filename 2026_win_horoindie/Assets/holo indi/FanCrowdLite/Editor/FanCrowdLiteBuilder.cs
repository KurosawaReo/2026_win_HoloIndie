using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Rendering;

public static class FanCrowdLiteBuilder
{
    sealed class Geometry
    {
        readonly List<Vector3> v = new List<Vector3>();
        readonly List<Color32> colors = new List<Color32>();
        readonly List<int> tri = new List<int>();
        void Point(Vector3 p, Color32 c) { v.Add(p); colors.Add(c); }
        void Face(int a,int b,int c) { tri.Add(a); tri.Add(b); tri.Add(c); }
        // Revolve the profile from bottom to top with a single vertex at each pole.
        public void Round(Vector3 center, Vector3 radius, Color32 mask, int sides, int steps, bool cylinder=false)
        {
            int start = v.Count;
            Point(center - Vector3.up*radius.y, mask);
            for (int k=1;k<steps;k++)
            {
                float a = Mathf.PI*k/steps;
                float y = cylinder ? (k==1 ? -1f : 1f) : -Mathf.Cos(a);
                float r = cylinder ? 1f : Mathf.Sin(a);
                for (int j=0;j<sides;j++)
                {
                    float t = j*2*Mathf.PI/sides;
                    Point(center+Vector3.Scale(radius,new Vector3(r*Mathf.Cos(t),y,r*Mathf.Sin(t))),mask);
                }
            }
            int top = v.Count;
            Point(center + Vector3.up*radius.y, mask);
            for (int j=0;j<sides;j++)
            {
                int b=start+1+j, c=start+1+(j+1)%sides;
                Face(start,b,c);
                for (int k=1;k<steps-1;k++)
                {
                    Face(b,b+sides,c);
                    Face(c,b+sides,c+sides);
                    b+=sides; c+=sides;
                }
                Face(top,c,b);
            }
        }
        public Mesh Save(string folder,string name)
        {
            var mesh = new Mesh { name=name };
            mesh.SetVertices(v);
            mesh.SetColors(colors);
            mesh.SetTriangles(tri,0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,folder+"/"+name+".asset");
            return mesh;
        }
    }

    static Transform Piece(Transform parent,string name,Vector3 p,Mesh mesh,Material mat)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent,false);
        obj.transform.localPosition=p;
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=mat;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        renderer.lightProbeUsage=LightProbeUsage.Off;
        renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        return obj.transform;
    }

    [MenuItem("Tools/Fan Crowd/Create Lite Prefab")]
    static void Build()
    {
        Shader bodyShader=Shader.Find("FanCrowdLite/Body"), glow=Shader.Find("FanCrowdLite/Penlight");
        if (!bodyShader || !glow || ShaderUtil.ShaderHasError(bodyShader) || ShaderUtil.ShaderHasError(glow))
        { Debug.LogError("FanCrowdLite: Check URP and shader import errors."); return; }
        string folder=AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder("Assets","FanCrowdLiteGenerated"));
        if (string.IsNullOrEmpty(folder)) return;
        var body=new Material(bodyShader);
        AssetDatabase.CreateAsset(body,folder+"/Crowd.mat");
        string[] names={"Pink","Mint","Lilac","Gold"};
        string[] hex={"FF3399","20FFCB","A359FF","FFBA20"};
        var mats=new Material[4];
        for (int i=0;i<4;i++)
        {
            mats[i]=new Material(glow);
            ColorUtility.TryParseHtmlString("#"+hex[i],out Color tint);
            mats[i].SetColor("_Tint",tint);
            mats[i].SetFloat("_Phase",i*.25f);
            AssetDatabase.CreateAsset(mats[i],folder+"/"+names[i]+".mat");
        }
        var crowd=new Geometry();
        var grips=new List<Vector3>();
        int[] counts={5,6,4};
        for (int r=0;r<3;r++)
        for (int j=0;j<counts[r];j++)
        {
            float x=(j-(counts[r]-1)*.5f)*.51f;
            float y=.52f+r*.105f+.045f*Mathf.Sin(j*4+r);
            float z=(r-1)*.44f;
            var p=new Vector3(x,y,z);
            crowd.Round(new Vector3(x,y*.47f,z),new Vector3(.305f,y*.47f,.305f),Color.green,10,6);
            crowd.Round(p,new Vector3(.26f,.255f,.26f),Color.red,12,8);
            if (r==0)
                for(int s=-1;s<=1;s+=2)
                    crowd.Round(p+new Vector3(.082f*s,.096f,-.219f),new Vector3(.021f,.041f,.027f),Color.blue,8,5);
            if (j%2!=r%2) continue;
            float side=grips.Count%2==0 ? -1 : 1;
            var grip=p+new Vector3(side*.235f,.05f,-.165f);
            grips.Add(grip);
            crowd.Round(grip+new Vector3(-side*.028f,0,.015f),Vector3.one*.086f,Color.red,8,5);
        }
        var stick=new Geometry();
        stick.Round(Vector3.up*.075f,new Vector3(.039f,.075f,.039f),Color.black,10,3,true);
        stick.Round(Vector3.up*.365f,new Vector3(.045f,.215f,.045f),Color.white,10,3,true);
        Mesh main=crowd.Save(folder,"Fans"), pen=stick.Save(folder,"Penlight");
        var root=new GameObject("FanCrowdLite");
        GameObject prefab;
        try
        {
            Piece(root.transform,"Fans",Vector3.zero,main,body);
            var pivots=new Transform[grips.Count];
            for (int i=0;i<grips.Count;i++)
            {
                pivots[i]=Piece(root.transform,"Penlight_"+(i+1),grips[i],pen,mats[i%4]);
                pivots[i].localRotation=Quaternion.Euler(12,0,i%2==0 ? 12 : -12);
            }
            root.AddComponent<FanCrowdLiteWave>().pivots=pivots;
            var box=root.AddComponent<BoxCollider>();
            box.center=new Vector3(0,.435f,0);
            box.size=new Vector3(2.88f,.87f,1.32f);
            if (grips.Count!=8 || main.subMeshCount!=1 || pen.subMeshCount!=1 ||
                root.GetComponentsInChildren<MeshRenderer>().Length!=9)
                throw new System.InvalidOperationException("FanCrowdLite geometry validation failed");
            prefab=PrefabUtility.SaveAsPrefabAsset(root,folder+"/FanCrowdLite.prefab");
        }
        finally { Object.DestroyImmediate(root); }
        AssetDatabase.SaveAssets();
        if (!prefab) { Debug.LogError("FanCrowdLite: prefab save failed"); return; }
        var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Undo.RegisterCreatedObjectUndo(instance,"Create Fan Crowd Lite");
        Selection.activeGameObject=instance;
        Debug.Log("FanCrowdLite: "+folder+" | 9 renderers | "+(main.triangles.Length+8*pen.triangles.Length)/3+" triangles",instance);
    }
}
