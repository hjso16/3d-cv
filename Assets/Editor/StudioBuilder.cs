using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public partial class StudioBuilder
{
    const string ScenePath="Assets/Scenes/Studio.unity";
    [MenuItem("3D CV/Odayı yeniden oluştur")]
    public static void Generate() {
        if(!Application.isBatchMode && !EditorUtility.DisplayDialog("Sahneyi yenile","Studio sahnesi ve oda modelleri yeniden oluşturulacak. El ile yapılan değişiklikler kaybolabilir.","Yenile","İptal"))return;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var room=new GameObject("Kabin");
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Pastel.mat");
        if(!material) {
            material=new Material(Shader.Find("Studio/Pastel"));
            AssetDatabase.CreateAsset(material,"Assets/Art/Pastel.mat");
        }
        var builder=new StudioBuilder(); builder.Room();builder.SaveMeshes(room.transform,material);
        var lens=new GameObject("Main Camera",typeof(Camera)).GetComponent<Camera>();
        lens.tag="MainCamera";lens.orthographic=true;lens.clearFlags=CameraClearFlags.SolidColor;
        lens.backgroundColor=new Color32(238,244,255,255);lens.farClipPlane=40;
        lens.aspect=1.2f;
        Studio.Position(lens,Studio.Home,Studio.StartAngle,Studio.StartPitch,1);
        lens.ResetAspect();
        var app=new GameObject("Studio",typeof(Studio)).GetComponent<Studio>();
        app.lens=lens;app.fish=room.transform.Find("03 - Balik");
        app.data=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resume.json");
        EditorSceneManager.SaveScene(scene,ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null) {
            var rt=RenderTexture.GetTemporary(1280,1080,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            lens.targetTexture=rt;lens.Render();RenderTexture.active=rt;
            var img=new Texture2D(1280,1080,TextureFormat.RGB24,false);
            img.ReadPixels(new Rect(0,0,1280,1080),0,0);img.Apply();
            File.WriteAllBytes("Logs/Studio.png",img.EncodeToPNG());
            lens.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);
        }
    }
    [MenuItem("3D CV/WebGL derle")]
    public static void Publish() {
        PlayerSettings.companyName="Hasan Bayram";PlayerSettings.productName="3D CV";
        PlayerSettings.WebGL.template="PROJECT:Studio";
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.dataCaching=false;
        PlayerSettings.WebGL.nameFilesAsHashes=false;
        PlayerSettings.WebGL.initialMemorySize=64;
        PlayerSettings.WebGL.exceptionSupport=WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new[]{ScenePath},"docs",BuildTarget.WebGL,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("WebGL build failed");
        File.WriteAllText("docs/.nojekyll","");
        File.Copy("Assets/Resume.json","docs/cv.json",true);
    }
    public static void CreateAndBuild(){Generate();Publish();}
}
