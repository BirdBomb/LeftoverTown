using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(MapModCreate))]
public class MapModCreateEditor : Editor
{
#if UNITY_EDITOR
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (GUILayout.Button("µØÍ¼ÅäÖÃ¡úmodTileMap"))
        {
            MapModCreate mapModCreate = (MapModCreate)target;
            if (mapModCreate != null)
            {
                mapModCreate.SetMapMod();
            }
        }
        if (GUILayout.Button("modTileMap¡úScriptableObject"))
        {
            MapModCreate mapModCreate = (MapModCreate)target;
            if (mapModCreate != null)
            {
                mapModCreate.WriteMapMod();
            }
        }

    }
#endif
}