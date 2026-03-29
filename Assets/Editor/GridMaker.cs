using Unity.Properties;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
public class GridMaker : EditorWindow
{
    GenerateGrid generator;
    [MenuItem("Grid/Grid Window")]
    public static void ShowExample()
    {
        GridMaker wnd = GetWindow<GridMaker>();
        wnd.titleContent = new GUIContent("Grid Window");
    }


    public void OnGUI()
    {
        generator = (GenerateGrid)EditorGUILayout.ObjectField("Target Grid", generator, typeof(GenerateGrid), true);
        if(GUILayout.Button("Remake Grid"))
        {
            generator.GenerateNewGrid();
        }
    }
}
