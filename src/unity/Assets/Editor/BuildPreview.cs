using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BuildPreview
{
    [MenuItem("Heat Royale/Build universal Mac app")]
    public static void Build()
    {
        string project=Directory.GetParent(Application.dataPath).FullName;
        string dest=Environment.GetEnvironmentVariable("HEAT_APP") ?? Path.Combine(project,"Build","Heat Royale 23.6.1.app");
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        string scene="Assets/Kopi88.unity";
        if(!File.Exists(scene)){
            var empty=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            EditorSceneManager.SaveScene(empty,scene);
        }
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(scene,true)};
        PlayerSettings.companyName="Kopi Arcade";
        bool duo=Environment.GetEnvironmentVariable("HEAT_DUO_PREVIEW")=="1";
        bool scenePreview=Environment.GetEnvironmentVariable("HEAT_SCENE_PREVIEW")=="1";
        bool storyPreview=Environment.GetEnvironmentVariable("HEAT_STORY_PREVIEW")=="1";
        bool preview=storyPreview||scenePreview||duo||Environment.GetEnvironmentVariable("HEAT_SUMMER_PREVIEW")=="1";
        PlayerSettings.productName=storyPreview?"Heat Royale 23.6 Preview":scenePreview?"Heat Royale 23.5 Preview":duo?"Heat Royale KEN BRAN 2.0":preview?"Heat Royale SUMMER 2.0":"Heat Royale 23.6.1";
        PlayerSettings.bundleVersion=storyPreview?"23.6.0":scenePreview?"23.5.0":"23.6.1";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, storyPreview?"com.kopiarcade.story236":scenePreview?"com.kopiarcade.scene235":duo?"com.kopiarcade.duo2preview":preview?"com.kopiarcade.summer2preview":"com.kopiarcade.heatroyale23lan");
        PlayerSettings.colorSpace=ColorSpace.Gamma;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=800;
        PlayerSettings.runInBackground=false;
        PlayerSettings.macRetinaSupport = false;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        EditorUserBuildSettings.SetPlatformSettings("Standalone","OSXUniversal","Architecture","x64ARM64");
        PlayerSettings.SplashScreen.show=false;
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Flame.png");
        if(icon!=null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{icon},IconKind.Application);
        AssetDatabase.SaveAssets();
        bool windows = Environment.GetEnvironmentVariable("HEAT_WIN")=="1";
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
          scenes=new[]{scene},locationPathName=dest,
          target=windows ? BuildTarget.StandaloneWindows64 : BuildTarget.StandaloneOSX,
          // NSIS compresses the Windows data files during packaging.
          options=windows ? BuildOptions.None : preview ? BuildOptions.CompressWithLz4 : BuildOptions.CompressWithLz4HC
        });
        Debug.Log("HEAT BUILD "+report.summary.result+" at "+dest+" total="+report.summary.totalSize);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed");
    }
}
