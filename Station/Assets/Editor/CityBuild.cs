using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public static partial class CityBuild {
    static string root = "Assets/Scenes/";
    static string output = "results/";
    static Dictionary<string,Material> materials = new Dictionary<string,Material>();
    static List<EditorBuildSettingsScene> scenes=new List<EditorBuildSettingsScene>();
    static List<string> log=new List<string>();
    const string dark="263A4D",white="FFF4D9",teal="22877D",red="CC5038",yellow="F2B447",glass="84BBC6",brown="B77550";
    static Vector3 V(float x,float y,float z){return new Vector3(x,y,z);}
    static Color C(string value){Color c;if(!ColorUtility.TryParseHtmlString("#"+value,out c))throw new System.Exception(value);return c;}
    static Material Mat(string color){
        if(materials.ContainsKey(color))return materials[color];
        var path="Assets/Palette/M_"+color+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){
            m=new Material(Shader.Find("Standard"));m.color=C(color);m.SetFloat("_Glossiness",.16f);
            AssetDatabase.CreateAsset(m,path);
        }
        materials[color]=m;return m;
    }
    static Transform Node(string name,Vector3 position,Transform parent=null){
        var t=new GameObject(name).transform;
        if(parent)t.SetParent(parent,false);t.localPosition=position;return t;
    }
    static Transform Shape(Transform p,string name,Vector3 pos,Vector3 scale,string color, bool solid=false, PrimitiveType type=PrimitiveType.Cube){
        var go=GameObject.CreatePrimitive(type);go.name=name;
        if(p)go.transform.SetParent(p,false);
        go.transform.localPosition=pos;
        go.transform.localScale=scale;
        go.GetComponent<Renderer>().sharedMaterial=Mat(color);
        if(!solid && go.GetComponent<Collider>())Object.DestroyImmediate(go.GetComponent<Collider>());
        return go.transform;
    }
    static Transform Box(Transform p,string name,float x,float y,float z,float w,float h,float d,string c,bool solid=false){
        return Shape(p,name,V(x,y,z),V(w,h,d),c,solid);
    }
    static Rigidbody Body(Transform t,bool frozen=false,float mass=1){
        var rb=t.gameObject.AddComponent<Rigidbody>();rb.mass=mass;rb.isKinematic=frozen;
        rb.interpolation=RigidbodyInterpolation.Interpolate;return rb;
    }
    static Camera Cam(string name, Vector3 pos,Vector3 at,float ortho=0){
        var t=Node(name,pos);t.LookAt(at);
        var c=t.gameObject.AddComponent<Camera>();c.clearFlags=CameraClearFlags.SolidColor;
        c.nearClipPlane=.05f;c.farClipPlane=180f;c.backgroundColor=C("D8E9ED");
        if(ortho>0){c.orthographic=true;c.orthographicSize=ortho;}
        c.fieldOfView=55;return c;
    }
    static Light Lamp(Transform p,string name,LightType kind,Vector3 pos,Vector3 angles,string color,float power,float range=20,float angle=45){
        var l=Node(name,pos,p).gameObject.AddComponent<Light>();
        l.type=kind;l.color=C(color);l.intensity=power;l.range=range;l.spotAngle=angle;
        l.transform.localEulerAngles=angles;
        if(kind==LightType.Directional){l.shadows=LightShadows.Soft;l.shadowStrength=.64f;l.shadowBias=.04f;}
        return l;
    }
    static void Check(bool ok,string s){
        if(!ok)throw new System.Exception("CITY_FAIL "+s);
        log.Add("PASS "+s);Debug.Log("CITY_PASS "+s);
    }
    static void NewScene(){
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=C("93A8B6");RenderSettings.ambientIntensity=1;
        RenderSettings.reflectionIntensity=.25f;RenderSettings.fog=false;
        RenderSettings.skybox=null;QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowDistance=110;QualitySettings.pixelLightCount=8;
    }
    static void Save(string name){
        var sc=EditorSceneManager.GetActiveScene();
        string path=root+name+".unity";
        if(!EditorSceneManager.SaveScene(sc,path))throw new System.Exception(path);
        scenes.Add(new EditorBuildSettingsScene(path,true));
        log.Add(name+" | objects="+Object.FindObjectsOfType<Transform>().Length
           +" cameras="+Object.FindObjectsOfType<Camera>().Length
           +" colliders="+Object.FindObjectsOfType<Collider>().Length
           +" rigidbodies="+Object.FindObjectsOfType<Rigidbody>().Length);
    }
    static void Shot(Camera c,string name,int w=960,int h=540){
        Physics.SyncTransforms();
        var prev=RenderTexture.active;var target=c.targetTexture;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32);
        var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
        int display=c.targetDisplay;c.targetDisplay=0;
        try{
            c.targetTexture=rt;c.aspect=(float)w/h;c.Render();RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
            File.WriteAllBytes(output+name+".png",tex.EncodeToPNG());
        } finally{
            c.targetTexture=target;c.targetDisplay=display;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(tex);
        }
    }
    static void Intro(){
        NewScene();
        Lamp(null,"Sun",LightType.Directional,V(0,8,2),V(53,-32,0),"FFF1CA",1.17f);
        Box(null,"Ground",0,-.1f,0,9,.2f,6,"9DBDB2",true);
        Box(null,"First cube",0,.75f,0,1.5f,1.5f,1.5f,red,true);
        var cam=Cam("Main Camera",V(4,3,-6),V(0,.5f,0),3);cam.tag="MainCamera";
        Save("01_First");Shot(cam,"01_first");
        Check(cam.orthographic && GameObject.Find("First cube").GetComponent<Collider>(),"01 camera, ground, cube");
        NewScene();
        Shape(null,"Ground",Vector3.zero,V(2.6f,1,1.6f),"CFD8D5",true,PrimitiveType.Plane);
        var cube=Box(null,"Block",-5,1,0,2.1f,2,1.6f,red,true);
        var ball=Shape(null,"Ellipsoid",V(-1.7f,.85f,.2f),V(2.4f,1.7f,1.7f),"F6BB54",true,PrimitiveType.Sphere);
        var cyl=Shape(null,"Cylinder",V(1.7f,1.42f,0),V(1.65f,1.42f,1.45f),"258A87",true,PrimitiveType.Cylinder);
        var capsule=Shape(null,"Capsule",V(5,1.69f,.3f),V(1.7f,1.69f,1.4f),"427CBE",true,PrimitiveType.Capsule);
        RenderSettings.ambientLight=C("828796");
        Lamp(null,"Directional",LightType.Directional,V(-6,8,-2),V(51,32,0),"FFF6E0",.9f);
        Lamp(null,"Point",LightType.Point,V(-3,2.25f,-2.2f),Vector3.zero,"FF9950",2.5f,7);
        Lamp(null,"Spot",LightType.Spot,V(4,5,-3),V(53,0,0),"A3D9FF",4,10,56);
        var ca=Cam("Directional view",V(0,8,-16),V(0,1,0),4.8f);
        var cb=Cam("Point view",V(-4.8f,3.8f,-10.3f),V(-.6f,1,0),4.48f);
        var cc=Cam("Spot view",V(5,5,-11),V(.5f,1,0),4.48f);
        ca.targetDisplay=0;cb.targetDisplay=1;cc.targetDisplay=2;ca.tag="MainCamera";
        ca.gameObject.AddComponent<Views>().displays=new[]{ca,cb,cc};
        Save("02_Light");
        Check(Object.FindObjectsOfType<Camera>().Select(k=>k.targetDisplay).Distinct().Count()==3 && Object.FindObjectsOfType<Light>().Select(k=>k.type).Distinct().Count()==3,"02 three displays and light types");
        Shot(ca,"02_display1");Shot(cb,"02_display2");Shot(cc,"02_display3");
        var summary=Cam("Inspector",V(8,12,-15),V(0,0,0),6.4f);
        Shot(summary,"02_scene");Object.DestroyImmediate(summary.gameObject);
        cube.gameObject.AddComponent<Move>();
        cyl.gameObject.AddComponent<Resize>();
        capsule.gameObject.AddComponent<Rotate>();
        var a=ball.gameObject.AddComponent<Move>();
        var b=ball.gameObject.AddComponent<Rotate>();
        var e=ball.gameObject.AddComponent<Resize>();
        Save("03_Transform");
        a.Apply(Vector3.up,.5f);cube.GetComponent<Move>().Apply(Vector3.up,.5f);
        e.Apply(new Vector3(0,1,0),1);b.Apply(Vector3.forward,.65f);
        capsule.GetComponent<Rotate>().Apply(Vector3.forward,.7f);
        cyl.GetComponent<Resize>().Apply(V(1,-.4f,.3f),1);
        Check(Mathf.Abs(ball.position.y-1.85f)<.001f&&Mathf.Abs(ball.localScale.y-2.7f)<.001f&&Mathf.Abs(ball.eulerAngles.z-39)<.01f,"03 combined Move/Rotate/Resize");
        Shot(ca,"03_after");
        e.Apply(Vector3.one*20,1);Check(ball.localScale.x==5 && ball.localScale.y==5,"03 maximum dimension");
        e.Apply(-Vector3.one*20,1);Check(Mathf.Abs(ball.localScale.x-.2f)<.001f,"03 minimum dimension");
    }
    [MenuItem("Study/Rebuild and verify teaching scenes")]
    public static void Build(){
        Directory.CreateDirectory(output);log.Clear();scenes.Clear();
        if(!AssetDatabase.IsValidFolder("Assets/Palette"))AssetDatabase.CreateFolder("Assets","Palette");
        log.Add("Unity "+Application.unityVersion+" | "+SystemInfo.graphicsDeviceType+" | "+SystemInfo.graphicsDeviceName);
        try{
            Intro();Town();EditorBuildSettings.scenes=scenes.ToArray();AssetDatabase.SaveAssets();
            Check(scenes.Count==8,"8 scene files saved");
            EditorSceneManager.OpenScene(scenes[scenes.Count-1].path);
            Check(Object.FindObjectsOfType<MonoBehaviour>().All(m=>m!=null),"12 final scene re-opened");
        }finally{File.WriteAllLines(output+"checks.txt",log);}
    }
}
