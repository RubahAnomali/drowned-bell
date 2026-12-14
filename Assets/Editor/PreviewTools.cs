using UnityEditor;
using UnityEngine;
using DrownedBell.Core;
using DrownedBell.Game;

/// <summary>
/// Drowned Bell > Preview: draws a chapter's rooms in the Scene view without pressing Play. The game builds
/// everything from code at runtime, so an edit-mode scene is empty; this builds the same level view into a
/// temporary object (never saved with the scene). Use Clear Preview to remove it.
/// </summary>
public static class PreviewTools
{
    const string RootName = "Level Preview (not saved)";

    static void Show(Level level)
    {
        Clear();
        var root = new GameObject(RootName) { hideFlags = HideFlags.DontSave };
        var world = new World(level: level);
        new LevelView(world, root.transform);
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.DontSave;
        Frame(level);
    }

    static void Frame(Level level)
    {
        SceneView view = SceneView.lastActiveSceneView ?? SceneView.sceneViews[0] as SceneView;
        if (view == null) return;
        view.in2DMode = true;
        RoomInfo first = level.Rooms[0];
        view.LookAt(new Vector3((first.MinX + first.MaxX) * 0.5f, (first.MinY + first.MaxY) * 0.5f, 0f), Quaternion.identity, 11f, true);
        view.Repaint();
    }

    [MenuItem("Drowned Bell/Preview/I  Drowned Belfry")]
    static void Belfry() => Show(Level.Build());

    [MenuItem("Drowned Bell/Preview/II  Sluice Works")]
    static void Sluice() => Show(SluiceWorks.Build());

    [MenuItem("Drowned Bell/Preview/III  Sounding Archive")]
    static void Archive() => Show(SoundingArchive.Build());

    [MenuItem("Drowned Bell/Preview/IV  Tidal Engine")]
    static void Engine() => Show(TidalEngine.Build());

    [MenuItem("Drowned Bell/Preview/Clear Preview")]
    static void Clear()
    {
        GameObject old = GameObject.Find(RootName);
        if (old != null) Object.DestroyImmediate(old);
    }
}
