using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class HomeworkScenes
{
    internal const string Scripted = "Assets/Scenes/01_ScriptedPendulum.unity";
    internal const string Collision = "Assets/Scenes/02_RampCollision.unity";
    internal const string Damped = "Assets/Scenes/03_DampedPendulum.unity";
    internal const string Chaotic = "Assets/Scenes/04_ChaoticPendulum.unity";

    private const string PendingScene = "GraphicsHomework.PendingScene";

    static HomeworkScenes()
    {
        EditorApplication.playModeStateChanged += OpenAfterPlay;
    }

    [MenuItem("Homework/Scripted Pendulum", false, 10)]
    private static void ShowScripted() => Open(Scripted);

    [MenuItem("Homework/Ramp Collision", false, 11)]
    private static void ShowCollision() => Open(Collision);

    [MenuItem("Homework/Damped Pendulum", false, 12)]
    private static void ShowDamped() => Open(Damped);

    [MenuItem("Homework/Chaotic Pendulum", false, 13)]
    private static void ShowChaotic() => Open(Chaotic);

    private static void Open(string path)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            SessionState.SetString(PendingScene, path);
            EditorApplication.isPlaying = false;
            return;
        }

        OpenInEditMode(path);
    }

    private static void OpenAfterPlay(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode)
            return;

        string path = SessionState.GetString(PendingScene, "");
        if (path.Length == 0)
            return;

        SessionState.EraseString(PendingScene);
        EditorApplication.delayCall += () => OpenInEditMode(path);
    }

    private static void OpenInEditMode(string path)
    {
        if (SceneManager.GetActiveScene().path != path &&
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(path);
    }
}
