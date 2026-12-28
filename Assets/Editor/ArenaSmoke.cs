using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MareDosSinos;

// Editor only. Tests are opt-in and do not touch the serialized scene.
static class ArenaSmoke {
    const string ScenePath="Assets/Scenes/MestraDoPoente.unity";
    [MenuItem("Maré dos Sinos/Testar janela de defesa")]
    static void Timing() {
        var g=new GuardTiming();
        g.Down(1);g.Up(1.02);
        if(!g.Deflect(1.15)||g.Deflect(1.15))throw new System.Exception("Falha no limite da janela ou deflexão duplicada");
        g.Down(1.25);
        if(g.Deflect(1.24)||g.Deflect(1.401)||!g.Held(1.5))throw new System.Exception("Falha na defesa antecipada ou tardia");
        g.Up(1.52);g.Down(1.53);
        if(g.Window>=.15||!g.Deflect(1.64))throw new System.Exception("Falha na penalidade por repetição");
        g.Up(1.65);g.Down(1.7);
        if(!g.Deflect(1.85))throw new System.Exception("Falha ao recuperar a janela normal");
        Debug.Log("Janela de defesa validada");
    }

    [MenuItem("Maré dos Sinos/Testar combate e reiniciar duelo",true)]
    static bool CanCheck()=>Application.isPlaying && SceneManager.GetActiveScene().path==ScenePath;

    [MenuItem("Maré dos Sinos/Testar combate e reiniciar duelo")]
    static void Combat() {
        Timing();
        var duel=Object.FindAnyObjectByType<Duel>();
        if(duel!=null){duel.VerifyPrototype();duel.VerifyNight();}
    }

    [MenuItem("Maré dos Sinos/Gerar versão Windows",true)]
    static bool CanBuild()=>!EditorApplication.isPlayingOrWillChangePlaymode && !BuildPipeline.isBuildingPlayer;

    [MenuItem("Maré dos Sinos/Gerar versão Windows")]
    static void Windows(){
        if(!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        BuildEdition();
    }
    static bool BuildEdition(){
        var version=Edition.Number;
        var path="Win64-v"+version;
        var settings=new BuildPlayerOptions{
            scenes=new[]{ScenePath},locationPathName="Builds/"+path+"/MareDosSinos.exe",
            target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
        };
        var result=BuildPipeline.BuildPlayer(settings);
        if(result.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded){
            string dir="Builds/"+path;
            System.IO.Directory.CreateDirectory(dir+"/CustomMusic");
            System.IO.File.WriteAllText(dir+"/LEIA-ME.md",System.IO.File.ReadAllText("README.md").Split(new[]{"## Histórico das versões anteriores"},System.StringSplitOptions.None)[0]);
        }
        Debug.Log("Release "+version+" "+result.summary.result+" errors="+result.summary.totalErrors);
        return result.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded;
    }
}

