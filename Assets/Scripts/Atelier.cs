using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Duelist {
    // See ArtSource/atelier.py. The mesh archive stores evaluated Blender surfaces
    // without requiring the editor or Python on the player's machine.
    static readonly Dictionary<string,Mesh> shapes=new Dictionary<string,Mesh>();
    static Mesh Shape(string key){
        if(shapes.TryGetValue(key,out Mesh shape)&&shape)return shape;
        var archive=Resources.Load<TextAsset>("Atelier");
        using(var reader=new BinaryReader(new MemoryStream(archive.bytes))){
            int count=reader.ReadInt32();
            while(count-->0){
                string name=reader.ReadString();
                int n=reader.ReadInt32(),m=reader.ReadInt32();
                var v=new Vector3[n];var normals=new Vector3[n];var colors=new Color32[n];
                var indices=new int[m];
                Vector3 ReadPoint()=>new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                for(int i=0;i<n;i++){
                    v[i]=ReadPoint();normals[i]=ReadPoint();
                    colors[i]=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),reader.ReadByte());
                }
                for(int i=0;i<m;i++)indices[i]=reader.ReadInt32();
                var mesh=new Mesh{name=name,indexFormat=n>65535?IndexFormat.UInt32:IndexFormat.UInt16};

                var features=new Vector2[n];
                var tags=new Vector2[n];var weave=new Vector2[n];
                bool bob=name=="ABack"||name=="AFringe";
                bool ivory=name=="BBack"||name=="BFringe";
                bool trousers=name.EndsWith("Trouser"),sleeves=name.EndsWith("Sleeve"),face=name.EndsWith("Head");
                bool left=name.EndsWith("Left"),hand=left||name.EndsWith("Right");
                bool textile=name.EndsWith("Torso")||name.EndsWith("Forearm")||sleeves||trousers;
                float materialTag=bob?-1.25f:ivory?-1.43f:face?-.5f:textile?-2:-1;
                Vector2 detail=new Vector2(trousers?5:sleeves?6:name=="BForearm"?9:name=="ABrows"?2:face?3:hand?4:0,left?1:0);
                for(int i=0;i<n;i++){
                    // Separate iris, brow and face signals from cloth UVs and material colour.
                    if(name=="AEyes"){
                        var col=colors[i];
                        // Leave the curved sclera and contour. Paint the iris inside the lids in local space.
                        bool iris=col.r==7 || col.r==83 || col.r==231 || col.g==236;
                        features[i]=new Vector2(iris?-1:col.g==227?1:7,0);
                    }
                    else features[i]=detail;
                    if(hand){
                        // A little more taper on the outer fingers. Leave the palm and
                        // inner binding radius alone, including the minimum grip clearance.
                        Vector3 finger=v[i];
                        float radius=Sqrt(finger.x*finger.x+finger.z*finger.z);
                        float outer=InverseLerp(.028f,.046f,radius);
                        float small=InverseLerp(-.014f,-.041f,finger.y);
                        float side=left?-finger.x:finger.x;
                        float thumb=InverseLerp(.041f,.065f,-side)*InverseLerp(.008f,.026f,finger.y);
                        float contour=1-outer*(.092f*small+.038f*thumb);
                        finger.x*=contour;
                        finger.z*=contour;
                        finger.y-=thumb*.0025f;
                        v[i]=finger;
                        Color32 tone=colors[i];
                        float inner=1-InverseLerp(.027f,.041f,radius);
                        float ridge=Clamp01(normals[i].y*.7f+.3f)*outer;
                        colors[i]=Color32.Lerp(Color32.Lerp(tone,new Color32(99,36,21,255),inner*.34f),
                            new Color32(255,184,114,255),ridge*.16f);
                    }
                    if(bob||ivory){
                        // Warm sunset on the upper planes. Group the shadow at the nape.
                        float crown=InverseLerp(.078f,.215f,v[i].y)*Clamp01(normals[i].y+.18f);
                        float nape=InverseLerp(.034f,-.132f,v[i].y)*InverseLerp(.09f,-.12f,v[i].z);
                        Color32 upperTint=ivory?new Color32(255,228,181,255):new Color32(22,9,12,255);
                        Color32 lowTint=ivory?new Color32(92,53,41,255):new Color32(1,1,3,255);
                        colors[i]=Color32.Lerp(Color32.Lerp(colors[i],lowTint,nape*.43f),upperTint,crown*.31f);
                    }
                    // Warm half tone under the brows stays on the face when the linen lifts.
                    // Pigment on the cheekbone and under the jaw. Keep hair, linen and linework intact.
                    var skin=colors[i];
                    var baseTone=skin;
                    if((name=="AHead"&&skin.r==234&&skin.g>=132&&skin.g<=135)||
                       (name=="BHead"&&skin.r==197&&skin.g==106&&skin.b==60)){
                        var p=v[i];
                        float forward=InverseLerp(.049f,.134f,p.z);
                        float cheek=Clamp01(1-Pow((Abs(p.x)-.069f)/.052f,2)-Pow((p.y+.004f)/.038f,2))*forward;
                        float jaw=InverseLerp(-.044f,-.125f,p.y)*Clamp01(.42f-normals[i].y);
                        float ridge=forward*Clamp01(1-Abs(p.x)/.021f)*Clamp01(1-Abs(p.y-.012f)/.052f);
                        skin=Color32.Lerp(skin,new Color32(151,44,32,255),name=="AHead"?.31f*cheek:0);
                        skin=Color32.Lerp(skin,new Color32(97,39,32,255),.38f*jaw);
                        colors[i]=Color32.Lerp(skin,new Color32(255,197,126,255),.32f*ridge);
                    }
                    if(name=="BHead" && baseTone.r==197 && baseTone.g==106 && baseTone.b==60){
                        var pt=v[i];
                        float x=(Abs(pt.x)-.062f)/.064f;
                        float y=(pt.y-.008f)/.044f;
                        float shade=Clamp01(1-x*x-y*y)*InverseLerp(.073f,.135f,pt.z);
                        colors[i]=Color32.Lerp(colors[i],new Color32(139,54,36,255),shade*.51f);
                    }
                    // Bake once so the ink, shadow and lit passes share the same silhouette.
                    if(trousers){
                        var point=v[i];
                        float a=Atan2(point.z,point.x);
                        float fold=Sin(point.y*53+Sin(3*a)*1.39f);
                        float r=1.07f+.016f*Sin(7*a+point.y*3)+.014f*fold*SmoothStep(0,1,InverseLerp(.023f,.20f,Abs(point.y)));
                        if(name=="ATrouser"){
                            float knee=SmoothStep(0,1,InverseLerp(.038f,-.169f,point.y));
                            float band=1-SmoothStep(0,1,InverseLerp(-.193f,-.235f,point.y));
                            float pleat=Cos(6*a+point.y*6+Sin(a*2)*.7f);
                            float seam=Sin(68*point.y+2.2f*Sin(a+.82f));
                            float tuck=band*knee;
                            r+=tuck*(.051f*pleat+.037f*seam)-.046f*(1-band);
                            float ink=tuck*Clamp01((-seam-.22f)*1.6f)+.44f*Max(0,-pleat);
                            float rim=Clamp01(seam+.14f)*tuck+.34f*Max(0,pleat);
                            colors[i]=Color32.Lerp(Color32.Lerp(colors[i],new Color32(74,37,19,255),.37f*ink),
                                new Color32(221,154,86,255),rim*.33f);
                        }
                        v[i]=V(point.x*r,point.y,point.z*r);
                    }
                    // Break up the navy silhouette at the leading shoulder in backlight.
                    if(name=="ASleeve"&&colors[i].b>=17){
                        float edge=SmoothStep(0,1,InverseLerp(.08f,.92f,normals[i].y-.31f*normals[i].x));
                        colors[i]=Color32.Lerp(colors[i],new Color32(49,45,78,255),edge*.48f);
                    }
                    float swing=bob?SmoothStep(0,1,InverseLerp(.083f,-.156f,v[i].y)):0;
                    tags[i]=new Vector2(swing,materialTag);
                    weave[i]=new Vector2(v[i].x+.61f*v[i].z,v[i].y+.17f*v[i].z)*2.4f;
                }
                if(name=="AEyes"){
                    int write=0;
                    for(int k=0;k<m;k+=3){
                        if(features[indices[k]].x<0)continue;
                        for(int j=0;j<3;j++)indices[write++]=indices[k+j];
                    }
                    System.Array.Resize(ref indices,write);
                }
                mesh.vertices=v;mesh.uv3=features;mesh.uv=tags;mesh.uv2=weave;mesh.normals=normals;mesh.colors32=colors;mesh.triangles=indices;
                if(name.EndsWith("Torso"))FitBodice(mesh,v);
                if(name=="BHead"){
                    // Linen materials in the baked Atelier palette.
                    var skin=new List<int>();var linen=new List<int>();
                    for(int k=0;k<m;k+=3){
                        Color32 c=colors[indices[k]];
                        int rgb=c.r<<16|c.g<<8|c.b;
                        bool cloth=rgb==0x846245||rgb==0x976a4a||rgb==0xd3a879||rgb==0xb88d66||rgb==0xdbb187;
                        var list=cloth?linen:skin;
                        list.Add(indices[k]);list.Add(indices[k+1]);list.Add(indices[k+2]);
                    }
                    var cover=Object.Instantiate(mesh);
                    for(int j=0;j<n;j++)features[j]=new Vector2(8,0);
                    cover.uv3=features;
                    cover.triangles=linen.ToArray();cover.UploadMeshData(true);
                    shapes["BVeil"]=cover;mesh.triangles=skin.ToArray();
                }
                if(!ivory&&!left&&!name.EndsWith("Open"))mesh.UploadMeshData(true);
                shapes[name]=mesh;
            }
        }
        foreach(string actor in new[]{"A","B"}){
            var closed=shapes[actor+"Left"];
            if(shapes.TryGetValue(actor+"Open",out Mesh opened)){
                if(closed.vertexCount!=opened.vertexCount)throw new InvalidDataException("Topologia das mãos incompatível");
                closed.SetUVs(3,new List<Vector3>(opened.vertices));
                closed.SetUVs(4,new List<Vector3>(opened.normals));
                closed.bounds=new Bounds(Vector3.zero,Vector3.one*.28f);
                shapes.Remove(actor+"Open");Object.Destroy(opened);
            }
            closed.UploadMeshData(true);
        }
        return shapes[key];
    }
    static void FitBodice(Mesh mesh,Vector3[] vertices){
        var weights=new BoneWeight[vertices.Length];
        float[] centers={0,.103f,.297f,.513f};
        mesh.bindposes=new[]{Matrix4x4.identity,Matrix4x4.Translate(-Y*.103f),Matrix4x4.Translate(-Y*.297f),Matrix4x4.Translate(-Y*.513f-Z*.012f)};
        for(int i=0;i<vertices.Length;i++){
            float y=vertices[i].y;
            int j=y<centers[1]?0:y<centers[2]?1:2;
            float t=SmoothStep(0,1,InverseLerp(centers[j],centers[j+1],y));
            if(j==2)t*=.44f;
            weights[i]=new BoneWeight{boneIndex0=j,weight0=1-t,boneIndex1=j+1,weight1=t};
        }
        mesh.boneWeights=weights;
    }
    Mesh Model(string key)=>Shape((master?"B":"A")+key);
    Material[] wash;
    void Painted(Renderer renderer){
        if(wash==null)wash=new Material[]{silk,new Material(Resources.Load<Shader>("Ink"))};
        renderer.sharedMaterials=wash;
    }
    Transform Surface(Transform anchor,string key){
        var t=Joint(anchor,key);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=master&&(key=="Eyes"||key=="Brows")?Shape("A"+key):Model(key);
        var surface=t.gameObject.AddComponent<MeshRenderer>();
        if(key=="Back"||key=="Sleeve"||key=="Trouser"||key=="Forearm")Painted(surface);
        else surface.sharedMaterial=silk;
        return t;
    }
    Transform Face(){
        var skull=Surface(body,"Head");
        skull.localScale=master?V(.832f,.896f,.873f):V(.91f,.931f,.922f);
        if(master)veil=Surface(skull,"Veil");
        eyes=Surface(skull,"Eyes");brows=Surface(skull,"Brows");
        backHair=Surface(skull,"Back");fringe=Surface(skull,"Fringe");
        WindLocks();FinishingTouches(skull);
        return skull;
    }
    void Tailor(){
        var renderer=body.gameObject.AddComponent<SkinnedMeshRenderer>();
        renderer.sharedMaterial=silk;
        renderer.bones=new[]{pelvis,spine,chest,neck};
        renderer.rootBone=pelvis;renderer.sharedMesh=Model("Torso");
        renderer.localBounds=new Bounds(Y*.15f,new Vector3(1.6f,1.8f,1.6f));
        renderer.updateWhenOffscreen=true;
    }
}
}
