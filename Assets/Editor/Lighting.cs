using System;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class StudioBuilder
{
    // Accumulate soft shadows from a large area light and the sky. Each sample
    // builds an orthographic depth map, then tests visibility at each vertex.
    Color32[] LightRoom() {
        var p=points.ToArray();var normal=normals.ToArray();var tris=indices.ToArray();
        var result=new Color32[p.Length];
        const int N=640, samples=64, sun=20;
        float[][] exposure=new float[samples][];
        Parallel.For(0,samples,new ParallelOptions {MaxDegreeOfParallelism=6},s=>{
            float a=s*2.399963f;
            float h=(s-sun+.5f)/(samples-sun);
            float r=Sqrt(Max(0,1-h*h));
            Vector3 dir=s<sun ? (V(-.88f,1,-.34f)+V(Cos(a),0,Sin(a))*(.52f*Sqrt((s+.5f)/sun))).normalized
                              : V(r*Cos(a),h,-r*Sin(a));
            var u=Vector3.Cross(dir,Vector3.forward).normalized;var v=Vector3.Cross(dir,u);
            u*=N/11f;v*=N/11f;
            var projected=new Vector3[p.Length];var depth=new float[N*N];
            for(int i=0;i<p.Length;i++) {
                var q=p[i]-V(0,1.7f,0);
                projected[i]=V(N*.5f+Vector3.Dot(q,u),N*.5f+Vector3.Dot(q,v),10+Vector3.Dot(q,dir));
            }
            for(int i=0;i<tris.Length;i+=3) {
                var A=projected[tris[i]];var B=projected[tris[i+1]];var C=projected[tris[i+2]];
                var e=B-A;var f=C-A;float det=e.x*f.y-e.y*f.x;
                if(det<.00001f) continue;
                int x0=(int)Min(A.x,Min(B.x,C.x)),x1=(int)Max(A.x,Max(B.x,C.x));
                int y0=(int)Min(A.y,Min(B.y,C.y)),y1=(int)Max(A.y,Max(B.y,C.y));
                for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++) {
                    float dx=x-A.x,dy=y-A.y;
                    float b=dx*f.y-dy*f.x,c=e.x*dy-e.y*dx;
                    if(b<0||c<0||b+c>det)continue;
                    int address=x+y*N;
                    depth[address]=Max(depth[address],A.z+(b*e.z+c*f.z)/det);
                }
            }
            var light=exposure[s]=new float[p.Length];
            for(int i=0;i<p.Length;i++) {
                float cosine=Vector3.Dot(normal[i],dir);
                if(cosine<=0)continue;
                var q=projected[i];
                float blocker=depth[(int)(q.x+.5f)+N*(int)(q.y+.5f)]-q.z;
                if(blocker*Max(.1f,cosine)<.018f)light[i]=cosine;
            }
        });
        for(int i=0;i<p.Length;i++) {
            var c=paint[i];float direct=0,sky=0;
            for(int j=0;j<sun;j++)direct+=exposure[j][i]/sun;
            for(int j=sun;j<samples;j++)sky+=exposure[j][i]/(samples-sun);
            float l=.55f+.45f*sky+.36f*direct+.045f*normal[i].y;
            if(c.a>0) {
                c.r*=l+.06f*direct;
                c.g*=l+.014f;
                c.b*=l+.095f-.09f*direct;
            }
            c.a=1;result[i]=c;
        }
        return result;
    }
}
