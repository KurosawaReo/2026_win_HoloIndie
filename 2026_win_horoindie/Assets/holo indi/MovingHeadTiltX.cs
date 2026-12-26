/*
	- MovingHeadTiltX.cs -
	ムービングライトの首を、角度1と角度2の間で振る。
*/
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using System.Reflection;

// Attach once per head. Uses the existing MovingLightController when present.
// The controller is optional so this also compiles in a mesh-only Unity project.
[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public sealed class MovingHeadTiltX : MonoBehaviour
{
    [Tooltip("任意。自動検索できないときだけ、このheadをTilt Pivotに設定したMovingLightControllerを指定")]
    public MonoBehaviour controller;
    [Header("- angle -\n置いた向きを0度とする")]
    [Range(-180f, 180f)] public float angle1 = -10f;
    [Range(-180f, 180f)] public float angle2 = 10f;
    [Tooltip("角度1と角度2を往復する。オフなら角度1で止まる")]
    public bool autoSwing = true;
    [Tooltip("1往復の秒数")]
    [Min(0.1f)] public float periodSeconds = 4f;

    [Header("- gizmo -\n選択中だけ表示")]
    [Tooltip("線の長さ")]
    [SerializeField, Min(0.1f)] private float gizmoLength = 20f;
    [Tooltip("子に光の筋もLightもない時に使う、光の向き")]
    [SerializeField] private Vector3 beamAxis = Vector3.up;

    Quaternion rest;
    MonoBehaviour driver;
    FieldInfo tilt;
    float origin, last;
    bool activeControl, sent, viaDriver;
    delegate void SetPanTilt(float pan,float tilt);
    SetPanTilt setAngles;
    FieldInfo pan;

    static FieldInfo Field(MonoBehaviour c,string key) => c.GetType().GetField(key, BindingFlags.Public | BindingFlags.Instance);
    static bool Matches(MonoBehaviour c,Transform head)
    {
        return c && c.GetType().Name=="MovingLightController" &&
            Field(c,"tiltPivot")?.GetValue(c) as Transform == head;
    }

    void OnEnable()
    {
        rest=transform.localRotation;
        driver=controller;
        sent=activeControl=viaDriver=false;
        if (!driver)
        {
            foreach (var c in GetComponentsInParent<MonoBehaviour>(true))
                if (Matches(c,transform)) { driver=c; break; }
            if (!driver)
                foreach (var c in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                    if (Matches(c,transform)) { driver=c; break; }
        }
        if (driver)
        {
            if (!Matches(driver,transform) || !(Field(driver,"panPivot")?.GetValue(driver) as Transform))
            {
                Debug.LogWarning("MovingHeadTiltX: Controller の Tilt Pivot はこの head、Pan Pivot は元の旋回軸に設定してください。",this);
                return;
            }
            pan=Field(driver,"pan");
            tilt=Field(driver,"tilt");
            var method=driver.GetType().GetMethod("SetPanTilt",new[]{typeof(float),typeof(float)});
            if (method==null || method.ReturnType!=typeof(void) || pan?.FieldType!=typeof(float) || tilt?.FieldType!=typeof(float))
            {
                Debug.LogWarning("MovingHeadTiltX: 既存ControllerのAPIが異なるため停止しました。",this);
                return;
            }
            setAngles=(SetPanTilt)System.Delegate.CreateDelegate(typeof(SetPanTilt),driver,method);
            origin=(float)tilt.GetValue(driver);
            viaDriver=true;
        }
        activeControl=true;
//      Debug.Log(viaDriver ? "MovingHeadTiltX: MovingLightController の Tilt を使用" : "MovingHeadTiltX: head のローカルXを使用",this);
    }

    void Update()
    {
        if (!activeControl) return;
        float a=CurrentAngle();
        if (!viaDriver)
        {
            transform.localRotation=rest*Quaternion.AngleAxis(a,Vector3.right);
            return;
        }
        if (!driver || !driver.isActiveAndEnabled) return;
        if (sent && Mathf.Abs((float)tilt.GetValue(driver)-last)>0.001f)
        {
            activeControl=false;
            Debug.LogWarning("MovingHeadTiltX: 別のTilt操作を検出したため停止。競合するCue等を停止して再度有効にしてください。",this);
            return;
        }
        setAngles((float)pan.GetValue(driver),Mathf.Clamp(origin+a,-135f,135f));
        last=(float)tilt.GetValue(driver);
        sent=true;
    }

    void OnDisable()
    {
        if (!activeControl) return;
        if (!viaDriver) transform.localRotation=rest;
        else if (driver && sent && Mathf.Abs((float)tilt.GetValue(driver)-last)<0.001f)
            setAngles((float)pan.GetValue(driver),origin);
        activeControl=false;
    }

    /// <summary>
    /// 今の角度を返す(往復の端はゆっくり).
    /// </summary>
    float CurrentAngle()
    {
        if (!autoSwing) return angle1;

        float rate=0.5f-0.5f*Mathf.Cos(2f*Mathf.PI*Time.time/Mathf.Max(0.1f,periodSeconds));
        return Mathf.Lerp(angle1,angle2,rate);
    }

    /// <summary>
    /// 角度1(水色), 角度2(黄色), 振れる範囲(白)を表示する.
    /// </summary>
    void OnDrawGizmosSelected()
    {
        Vector3 local=BeamDirection();
        Quaternion baseRotation=Application.isPlaying && activeControl ? rest : transform.localRotation;
        if (transform.parent) baseRotation=transform.parent.rotation*baseRotation;

        Vector3 Point(float angle) => transform.position+baseRotation*Quaternion.AngleAxis(angle,Vector3.right)*local*gizmoLength;

        DrawAngle(Point(angle1),Color.cyan,$"角度1: {angle1:0}");
        DrawAngle(Point(angle2),Color.yellow,$"角度2: {angle2:0}");

        const int STEP=24; //弧の分割数.
        Gizmos.color=Color.white;
        for (int i=0;i<STEP;i++)
            Gizmos.DrawLine(Point(Mathf.Lerp(angle1,angle2,(float)i/STEP)),Point(Mathf.Lerp(angle1,angle2,(i+1f)/STEP)));
    }

    /// <summary>
    /// 光の向き(headから見た向き)を返す. 一番遠くまで伸びる子の見た目を, 光の筋とみなす.
    /// </summary>
    Vector3 BeamDirection()
    {
        Vector3 farthest=Vector3.zero;
        foreach (Renderer shape in GetComponentsInChildren<Renderer>())
        {
            if (shape.transform==transform) continue; //head本体は除く.

            Vector3 offset=shape.transform.TransformPoint(shape.localBounds.center)-transform.position;
            if (offset.sqrMagnitude>farthest.sqrMagnitude) farthest=offset;
        }
        if (farthest!=Vector3.zero) return transform.InverseTransformDirection(farthest.normalized);

        Light beam=GetComponentInChildren<Light>();
        return beam ? transform.InverseTransformDirection(beam.transform.forward) : beamAxis.normalized;
    }

    /// <summary>
    /// 1本の線と名前を表示する.
    /// </summary>
    void DrawAngle(Vector3 end,Color color,string label)
    {
        Gizmos.color=color;
        Gizmos.DrawLine(transform.position,end);
#if UNITY_EDITOR
        Handles.Label(end,label);
#endif
    }
}
