using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Only this explicit command-line entry point starts the preview. The game's
// AfterSceneLoad hook creates Showdown and the studio coroutine exits Unity.
public static class BranPreview
{
    public static void Run()
    {
        string[] args = Environment.GetCommandLineArgs();
        if (!Application.isBatchMode || Array.IndexOf(args, "-branStudio") < 0 ||
            Array.IndexOf(args, "-kopiQA") < 0)
            throw new InvalidOperationException("Use preview233.sh for the BRAN studio.");
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            throw new InvalidOperationException("BRAN studio needs a graphics device.");
        // Allow the editor to finish creating its search database and asset
        // registry before play-mode domain reload begins.
        var after=EditorApplication.timeSinceStartup+1.5;
        EditorApplication.update+=Begin;
        void Begin()
        {
            if(EditorApplication.isUpdating||EditorApplication.isCompiling||EditorApplication.timeSinceStartup<after)return;
            EditorApplication.update-=Begin;
            Enter();
        }
    }

    static void Enter()
    {
        EditorSceneManager.OpenScene("Assets/Kopi88.unity", OpenSceneMode.Single);
        Debug.Log("BRAN studio entering Editor Play Mode on " + SystemInfo.graphicsDeviceType);
        EditorApplication.EnterPlaymode();
    }
}
