using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;

// Construct indexed parametric surfaces in room coordinates. Light is baked once
// in the editor, so even a mobile browser only needs vertex colours at runtime.
public partial class StudioBuilder
{
    readonly List<Vector3> points = new(), normals = new();
    readonly List<Color> paint = new();
    readonly List<int> indices = new();
    readonly List<(string name,int start,int offset)> parts = new();
    Matrix4x4 frame = Matrix4x4.identity;
    void Group(string name) => parts.Add((name,points.Count,indices.Count));
    static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
    static Color Tint(string hex) {
        if(!ColorUtility.TryParseHtmlString("#"+hex.TrimStart('!'),out var c)) throw new Exception(hex);
        c.a = hex.StartsWith("!") ? 0 : 1;
        return c;
    }
    void Local(Vector3 center,Vector3 rotation,Action build) {
        var saved=frame;
        frame*=Matrix4x4.TRS(center,Quaternion.Euler(rotation),Vector3.one);
        build();
        frame=saved;
    }
    void Surface(int cols,int rows,string hex,Func<int,int,(Vector3 p,Vector3 n)> eval) {
        Color color=Tint(hex);
        for(int j=0;j<=rows;j++) for(int i=0;i<=cols;i++) {
            var s=eval(i,j);
            int k=points.Count;
            points.Add(frame.MultiplyPoint3x4(s.p));
            normals.Add(frame.MultiplyVector(s.n));
            paint.Add(color);
            if(i==0||j==0) continue;
            int a=k-cols-2,b=a+1,c=k-1;
            indices.Add(a);indices.Add(b);indices.Add(k);
            indices.Add(a);indices.Add(k);indices.Add(c);
        }
    }
    // Each box face gets narrow bevel strips and an evenly sampled interior.
    static float[] Axis(float length,float bevel) {
        int n=Max(1,CeilToInt((length-2*bevel)/.089f));
        int edge=bevel>0?2:0;
        float[] axis=new float[n+1+2*edge];
        for(int i=0;i<=n;i++) axis[i+edge]=(length-2*bevel)*(i/(float)n-.5f);
        if(edge>0) {
            axis[0]=-.5f*length;axis[1]=axis[0]+bevel*.59f;
            axis[axis.Length-1]=-axis[0];axis[axis.Length-2]=-axis[1];
        }
        return axis;
    }
    void Box(float x,float y,float z,float w,float h,float d,string hex,float bevel=0) {
        var size=V(w,h,d);var center=V(x,y,z);
        float r=Min(bevel,.495f*Min(w,Min(h,d)));
        Vector3 inner=.5f*size-Vector3.one*r;
        for(int k=0;k<3;k++) for(int side=-1;side<=1;side+=2) {
            int u=(k+1)%3,v=(k+2)%3;
            var xs=Axis(size[u],r); var ys=Axis(size[v],r);
            Surface(xs.Length-1,ys.Length-1,hex,(i,j)=>{
                Vector3 p=default,n=default;
                p[k]=side*.5f*size[k];p[u]=xs[i]*side;p[v]=ys[j];n[k]=side;
                if(r>0) {
                    var q=Vector3.Min(Vector3.Max(p,-inner),inner);
                    n=(p-q).normalized;p=q+n*r;
                }
                return (center+p,n);
            });
        }
    }
    void Ball(float x,float y,float z,float rx,float ry,float rz,string hex,int n=16) {
        Surface(n,n/2,hex,(i,j)=>{
            float a=2*PI*i/n,b=PI*(2f*j/n-.5f);
            float u=Cos(a)*Cos(b),v=Sin(b),t=-Sin(a)*Cos(b);
            return (V(x+u*rx,y+v*ry,z+t*rz),V(u/rx,v/ry,t/rz).normalized);
        });
    }
    void Round(float x,float y,float z,float r,float h,string hex,float top=-1,int n=24) {
        if(top<0)top=r;
        int rows=Max(1,CeilToInt(h/.075f));
        Surface(n,rows,hex,(i,j)=>{
            float a=2*PI*i/n,f=j/(float)rows,s=Lerp(r,top,f);
            return (V(x+Cos(a)*s,y+(f-.5f)*h,z-Sin(a)*s),V(Cos(a),(r-top)/h,-Sin(a)).normalized);
        });
        for(int sign=-1;sign<=1;sign+=2) {
            float radius=sign>0?top:r;
            int rings=Max(1,CeilToInt(radius/.065f));
            Surface(n,rings,hex,(i,j)=>{
                float a=2*PI*i/n,s=radius*j/rings;
                return (V(x+Cos(a)*s,y+sign*h*.5f,z+sign*Sin(a)*s),Vector3.up*sign);
            });
        }
    }
    void Ring(float x,float y,float z,float radius,float tube,string hex,int n=48) {
        Surface(n,10,hex,(i,j)=>{
            float a=2*PI*i/n,b=2*PI*j/10;
            var normal=V(Cos(a)*Cos(b),Sin(b),-Sin(a)*Cos(b));
            return (V(x+radius*Cos(a),y,z-radius*Sin(a))+normal*tube,normal);
        });
    }
    void Rod(Vector3 a,Vector3 b,float radius,string hex) {
        Local((a+b)*.5f,Quaternion.FromToRotation(Vector3.up,b-a).eulerAngles,
              ()=>Round(0,0,0,radius,(a-b).magnitude,hex,-1,12));
    }
    void SaveMeshes(Transform root,Material material) {
        Color32[] colors=LightRoom();
        Group("end");
        for(int i=0;i<parts.Count-1;i++) {
            var part=parts[i];int count=parts[i+1].start-part.start;
            var mesh=new Mesh { name=part.name };
            if(count>65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(points,part.start,count);
            mesh.SetColors(colors,part.start,count);
            var tris=indices.GetRange(part.offset,parts[i+1].offset-part.offset).ToArray();
            for(int j=0;j<tris.Length;j++)tris[j]-=part.start;
            mesh.SetTriangles(tris,0);
            mesh.RecalculateBounds();
            string path="Assets/Art/"+part.name+".asset";
            var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(existing==null)AssetDatabase.CreateAsset(mesh,path);
            else {EditorUtility.CopySerialized(mesh,existing);mesh=existing;}
            var obj=new GameObject(part.name,typeof(MeshFilter),typeof(MeshRenderer));
            obj.transform.SetParent(root,false);
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;
            obj.GetComponent<MeshRenderer>().sharedMaterial=material;
        }
        Debug.Log($"Studio: {points.Count} vertices, {indices.Count/3} triangles");
    }
}
