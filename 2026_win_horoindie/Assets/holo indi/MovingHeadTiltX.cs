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
    [Range(0f,45f)] public float amplitude = 10f;
    [Min(0.1f)] public float periodSeconds = 4f;
    public bool invert;
    public bool autoSwing = true;
    [Range(-45f,45f)] public float manualOffset;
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
        Debug.Log(viaDriver ? "MovingHeadTiltX: MovingLightController の Tilt を使用" : "MovingHeadTiltX: head のローカルXを使用",this);
    }

    void Update()
    {
        if (!activeControl) return;
        float a=autoSwing ? amplitude*Mathf.Sin(2f*Mathf.PI*Time.time/Mathf.Max(0.1f,periodSeconds)) : manualOffset;
        if (invert) a=-a;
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
}
