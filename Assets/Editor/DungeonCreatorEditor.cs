using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Dungeon))]
public class DungeonCreatorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        Dungeon dungeon = (Dungeon)target;
        if (GUILayout.Button("Create New Dungeon"))
        {
            dungeon.DungeonCreator();
        }
        if (GUILayout.Button("Clear Dungeon"))
        {
            dungeon.DestroyAllChildren();
        }
    }
}
