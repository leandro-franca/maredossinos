using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;

public static class WebRelease {
    const string Ticket="Mare.WebExport";
    const string Output="Builds/Web";
    [MenuItem("Maré dos Sinos/Exportar para GitHub Pages %#j")]
    public static void Export(){
        if(EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)throw new InvalidOperationException("Encerre o Play Mode antes da exportação.");
        if(EditorUserBuildSettings.activeBuildTarget==BuildTarget.WebGL){Build();return;}
        SessionState.SetBool(Ticket,true);
        if(!EditorUserBuildSettings.SwitchActiveBuildTargetAsync(BuildTargetGroup.WebGL,BuildTarget.WebGL)){
            SessionState.EraseBool(Ticket);
            throw new InvalidOperationException("Verifique o módulo WebGL no Unity Hub.");
        }
    }
    [InitializeOnLoadMethod]
    static void AfterReload(){
        if(SessionState.GetBool(Ticket,false))EditorApplication.update+=Resume;
    }
    static void Resume(){
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        EditorApplication.update-=Resume;
        SessionState.EraseBool(Ticket);
        if(EditorUserBuildSettings.activeBuildTarget==BuildTarget.WebGL)Build();
    }
    public static void Build(){
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)throw new BuildFailedException("Use -buildTarget WebGL");
        var template=PlayerSettings.WebGL.template;
        var format=PlayerSettings.WebGL.compressionFormat;
        var fallback=PlayerSettings.WebGL.decompressionFallback;
        var hashes=PlayerSettings.WebGL.nameFilesAsHashes;
        var threads=PlayerSettings.WebGL.threadsSupport;
        var version=PlayerSettings.bundleVersion;
        try{
            PlayerSettings.WebGL.template="PROJECT:Poente";
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback=true;
            PlayerSettings.WebGL.nameFilesAsHashes=true;
            PlayerSettings.WebGL.threadsSupport=false;
            PlayerSettings.bundleVersion=MareDosSinos.Edition.Number;
            Directory.CreateDirectory(Output);
            File.WriteAllText("Library/WebStatus.txt","Compilando");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                target=BuildTarget.WebGL,scenes=new[]{"Assets/Scenes/MestraDoPoente.unity"},
                locationPathName=Output,options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("WebGL "+report.summary.result);
            File.WriteAllText(Output+"/.nojekyll","");
            File.WriteAllText("Library/WebStatus.txt","OK");
            Debug.Log("Maré dos Sinos Web OK");
        }catch(Exception error){
            File.WriteAllText("Library/WebStatus.txt",error.ToString());throw;
        }finally{
            PlayerSettings.WebGL.template=template;
            PlayerSettings.WebGL.compressionFormat=format;
            PlayerSettings.WebGL.decompressionFallback=fallback;
            PlayerSettings.WebGL.nameFilesAsHashes=hashes;
            PlayerSettings.WebGL.threadsSupport=threads;
            PlayerSettings.bundleVersion=version;
        }
    }
}
