using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace MareDosSinos {
// One coloured mesh per articulated part. Coordinates in metres, Y up.
internal sealed partial class Lacquer {
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly List<Color> colors=new List<Color>();
    readonly List<int> faces=new List<int>();
    public readonly Transform node;
    readonly Material material;
    public Lacquer(Transform parent,string name,Material paint){
        node=new GameObject(name).transform;
        node.SetParent(parent,false);material=paint;
    }
    public Transform Bake(){
        Mesh mesh=new Mesh{name=node.name};if(vertices.Count>65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;mesh.SetVertices(vertices);mesh.SetColors(colors);
        mesh.SetTriangles(faces,0);mesh.RecalculateNormals();
        node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        node.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
        return node;
    }
    public void Rings(string hex,int count,params (float y,float x,float z,float offset)[] profile){
        int start=vertices.Count;
        var color=Meadow.Tint(hex).linear;if(hex=="252032")color.a=0;
        for(int r=0;r<profile.Length;r++){
            var s=profile[r];
            for(int i=0;i<count;i++){
                float a=i*2*PI/count;
                float depth=Clamp01(-s.y*1.22f);
                float fold=count==64?1+depth*(.065f*Sin(12*a+.81f*s.y)+.026f*Cos(19*a-s.y)):1;
                vertices.Add(new Vector3(Sin(a)*s.x*fold,s.y,Cos(a)*s.z*fold+s.offset));colors.Add(color);
                if(r>0)Quad(start+(r-1)*count+i,start+(r-1)*count+(i+1)%count,count);
            }
        }
    }
    void Quad(int a,int b,int stride){
        faces.Add(a);faces.Add(b);faces.Add(a+stride);
        faces.Add(b);faces.Add(b+stride);faces.Add(a+stride);
    }
    public void Bead(string color,Vector3 center,float x,float y,float z,int n=10) {
        int start=vertices.Count;
        Rings(color,n,(-y,.001f,.001f,0),(-y*.73f,x*.7f,z*.7f,0),(0,x,z,0),(y*.73f,x*.7f,z*.7f,0),(y,.001f,.001f,0));
        for(int i=start;i<vertices.Count;i++)vertices[i]+=center;
    }
    public void Cord(string color,float width,params Vector3[] points){
        var c=Meadow.Tint(color).linear;if(color=="252032")c.a=0;
        int start=vertices.Count;
        Vector3 side=Vector3.zero;
        for(int j=0;j<points.Length;j++){
            Vector3 axis=(points[Min(j+1,points.Length-1)]-points[Max(0,j-1)]).normalized;
            if(j==0)side=Abs(axis.y)>.9f?Vector3.right:Vector3.up;
            side=Vector3.ProjectOnPlane(side,axis).normalized;
            var other=Vector3.Cross(axis,side);
            for(int i=0;i<7;i++){
                float a=2*PI*i/7;
                vertices.Add(points[j]+width*(side*Cos(a)+other*Sin(a)));colors.Add(c);
                if(j>0)Quad(start+(j-1)*7+i,start+(j-1)*7+(i+1)%7,7);
            }
        }
    }
    public void Lock(string color,Vector3 a,Vector3 b,Vector3 c,float width){
        int start=vertices.Count;
        Rings(color,8,(-.5f,.001f,.001f,0),(-.31f,width*.65f,width*.61f,0),(0,width,width*.81f,0),(.24f,width*.84f,width*.68f,0),(.5f,.004f,.004f,0));
        for(int i=0;i<40;i++){
            var p=vertices[start+i];float t=p.y+.5f;p.y=0;
            vertices[start+i]=p+Vector3.Lerp(c,a,t)+4*t*(1-t)*(b-(a+c)*.5f);
        }
    }
}
}
