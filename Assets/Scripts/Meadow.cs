using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

namespace MareDosSinos {
internal sealed partial class Meadow {
    readonly Dictionary<string,Material> paints = new Dictionary<string,Material>();
    readonly Transform root;
    readonly Material lit;
    readonly Shader sunset;
    static readonly Vector3 U=Vector3.up;
    public static Color Tint(string hex) {
        ColorUtility.TryParseHtmlString("#"+hex,out var color);
        return color;
    }
    public Transform Part(Transform parent,string name,Vector3 pos,Vector3 size,string hex,PrimitiveType shape=PrimitiveType.Cube) {
        var go=GameObject.CreatePrimitive(shape);
        go.name=name;
        var c=go.GetComponent<Collider>(); c.enabled=false; Object.Destroy(c);
        var t=go.transform; t.SetParent(parent,false); t.localPosition=pos; t.localScale=size;
        if(!paints.TryGetValue(hex,out Material m)){
            m=new Material(lit); m.color=Tint(hex); m.SetFloat("_Smoothness",.16f); paints[hex]=m;
        }
        go.GetComponent<Renderer>().sharedMaterial=m;
        return t;
    }
    Material Flat(int mode) {
        var m=new Material(sunset); m.SetFloat("_Mode",mode);return m;
    }
    public Meadow(Camera cam) {
        root=new GameObject("Campo dos Sinos").transform;
        var floor=GameObject.Find("Arena").GetComponent<Renderer>();
        lit=floor.sharedMaterial;
        floor.material.color=Tint("A57346");
        sunset=Resources.Load<Shader>("Poente");
        var light=Object.FindAnyObjectByType<Light>();
        light.transform.rotation=Quaternion.LookRotation(new Vector3(.27f,-.46f,-.96f));
        light.color=Tint("FFCB92");light.intensity=1.72f;
        light.shadows=LightShadows.Soft;light.shadowStrength=.89f;
        light.shadowBias=.54f;light.shadowNormalBias=.57f;
        RenderSettings.sun=light;
        Shader.SetGlobalTexture("_Ginkgo",Resources.Load<Texture2D>("Ginkgo"));
        RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=new Color(.76f,.65f,.72f);
        cam.farClipPlane=380;cam.nearClipPlane=.06f;cam.fieldOfView=51;
        cam.clearFlags=CameraClearFlags.SolidColor;
        var lens=cam.GetUniversalAdditionalCameraData();
        lens.renderPostProcessing=true;
        lens.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        lens.antialiasingQuality=AntialiasingQuality.High;
        Coast(floor);
    }
}
}
