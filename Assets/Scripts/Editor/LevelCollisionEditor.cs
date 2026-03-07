#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelCollision))]
public class LevelCollisionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        LevelCollision levelCollision = (LevelCollision)target;

        if(GUILayout.Button("Show Collision"))
        {
            levelCollision.ShowCollision(true);
        }

        if (GUILayout.Button("Hide Collision"))
        {
            levelCollision.ShowCollision(false);
        }
    }
}
#endif