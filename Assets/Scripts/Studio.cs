using System;
using UnityEngine;
using System.Runtime.InteropServices;

public class Studio : MonoBehaviour
{
    public Transform fish;
    public Camera lens;
    public TextAsset data;
    [Serializable] public class Entry { public string title, text, link, linkPrefix, linkLabel; }
    [Serializable] public class Section { public string title; public Entry[] items; }
    [Serializable] public class Resume { public Section[] sections; }
    Resume resume;
    // Porthole, monitor, shelf, computer, radio.
    readonly Vector3[] pins = {
        new(-1.87f,2.63f,2.5f),new(.2f,2.17f,2.08f),new(2f,1.48f,-.72f),
        new(1.74f,1.96f,1.54f),new(2.36f,2.83f,-1.04f)
    };
    public static readonly Vector3 Home = new(0,1.78f,0);
    public const float StartAngle=39;
    public const float StartPitch=27;
    int selected=-1;
    Vector3 center=Home;
    float yaw=StartAngle, pitch=StartPitch, targetYaw=StartAngle, targetPitch=StartPitch;
    float zoom=1, targetZoom=1;
    Vector2 scroll;
    Vector3 previous;
    bool dragging;
    bool instant;
    #if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void StudioPin(int i,float x,float y);
    [DllImport("__Internal")] static extern void StudioReady(string json);
    #endif
    void Start() {
        Application.targetFrameRate=60;
        QualitySettings.antiAliasing=4;
        resume=JsonUtility.FromJson<Resume>(data.text);
        #if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.captureAllKeyboardInput=false;
        StudioReady(data.text);
        #endif
    }
    public void FocusSection(int id) {
        selected=Mathf.Clamp(id,-1,pins.Length-1);
        targetYaw=selected<0?StartAngle:new float[]{20,22,64,28,68}[selected];
        targetPitch=selected<0?StartPitch:19;
        targetZoom=selected<0?1:1.66f;
        scroll=Vector2.zero;
    }
    public void Motion(int reduce) { instant=reduce==1; }
    public void RotateBy(float degrees) { targetYaw=Mathf.Clamp(targetYaw+degrees,8,82); }
    public void TiltBy(float degrees) { targetPitch=Mathf.Clamp(targetPitch+degrees,10,55); }
    public void ZoomBy(float amount) { targetZoom=Mathf.Clamp(targetZoom+amount,.85f,2.2f); }
    public static void Position(Camera cam,Vector3 focus,float angle,float elevation,float magnification) {
        var rotation=Quaternion.Euler(elevation,angle,0);
        cam.transform.SetPositionAndRotation(focus-rotation*Vector3.forward*16,rotation);
        cam.orthographicSize=Mathf.Max(4.14f,4.87f/cam.aspect)/magnification;
    }
    void Update() {
        #if !UNITY_WEBGL || UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Home))FocusSection(-1);
        for(int i=0;i<pins.Length;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))FocusSection(i);
        if(Input.GetMouseButtonDown(0)) {previous=Input.mousePosition;dragging=previous.x>Screen.width*.32f;}
        if(dragging&&Input.GetMouseButton(0)) {
            var delta=Input.mousePosition-previous;previous=Input.mousePosition;
            RotateBy(delta.x*.19f);TiltBy(-delta.y*.15f);
        }
        ZoomBy(Input.mouseScrollDelta.y*.074f);
        #endif
        float t=instant?1:1-Mathf.Exp(-7*Time.unscaledDeltaTime);
        center=Vector3.Lerp(center,selected<0?Home:pins[selected],t);
        yaw=Mathf.Lerp(yaw,targetYaw,t);pitch=Mathf.Lerp(pitch,targetPitch,t);
        zoom=Mathf.Lerp(zoom,targetZoom,t);
        Position(lens,center,yaw,pitch,zoom);
        if(!instant)fish.localPosition=new Vector3(.095f*Mathf.Sin(Time.time*1.2f),.05f*Mathf.Sin(Time.time*2.2f),0);
        #if UNITY_WEBGL && !UNITY_EDITOR
        if(selected<0)for(int i=0;i<pins.Length;i++) {
            Vector3 p=lens.WorldToViewportPoint(pins[i]);
            StudioPin(i,p.x,1-p.y);
        }
        #endif
    }
    #if !UNITY_WEBGL || UNITY_EDITOR
    void OnGUI() {
        float scale=Mathf.Min(Screen.width/1100f,Screen.height/660f);
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        float h=Screen.height/scale;
        lens.rect=new Rect(.31f,0,.69f,1);
        var text=new GUIStyle(GUI.skin.label) {fontSize=18,wordWrap=true};
        text.normal.textColor=new Color(.10f,.17f,.34f);
        var heading=new GUIStyle(text){fontSize=28,fontStyle=FontStyle.Bold};
        GUILayout.BeginArea(new Rect(36,32,295,h-58));
        GUILayout.Label("Hasan Bayram",heading);
        GUILayout.Label("Bilgisayar Öğretmenliği\nGeliştirici ve dalış eğitmeni",text);
        GUILayout.Space(20);
        if(selected<0) {
            for(int i=0;i<pins.Length;i++)if(GUILayout.Button(resume.sections[i].title,GUILayout.Height(47)))FocusSection(i);
            GUILayout.Space(20);GUILayout.Label("Fareyle sürükle ve tekerlekle yakınlaş. Ana görünüme dönmek için Esc tuşuna bas.",text);
        } else {
            if(GUILayout.Button("← Odaya dön",GUILayout.Height(38)))FocusSection(-1);
            if(selected>=0){
                var section=resume.sections[selected];GUILayout.Label(section.title,heading);
                scroll=GUILayout.BeginScrollView(scroll);
                foreach(var item in section.items) {
                    GUILayout.Label(item.title,new GUIStyle(text){fontStyle=FontStyle.Bold});
                    GUILayout.Label(item.text,text);
                    if(!string.IsNullOrEmpty(item.link)) {
                        var label=string.IsNullOrEmpty(item.linkLabel)?"Bağlantıyı aç":item.linkPrefix+" "+item.linkLabel;
                        if(GUILayout.Button(label)) Application.OpenURL(item.link);
                    }
                    GUILayout.Space(14);
                }
                GUILayout.EndScrollView();
            }
        }
        GUILayout.EndArea();
        if(selected<0)for(int i=0;i<pins.Length;i++) {
            Vector3 p=lens.WorldToScreenPoint(pins[i])/scale;
            if(GUI.Button(new Rect(p.x-46,h-p.y-16,92,32),resume.sections[i].title))FocusSection(i);
        }
    }
    #endif
}
