using UnityEngine;
using UnityEditor;

public class MeshInfo : EditorWindow
{
    private int vertexCount;
    private int submeshCount;
    private int triangleCount;

    [MenuItem("Tools/Mesh Info")]
    static void Init()
    {
        MeshInfo window = GetWindow<MeshInfo>();
        window.titleContent = new GUIContent("Mesh Info");
        window.Show();
    }

    void OnEnable()
    {
        Selection.selectionChanged += OnSelectionChange;
    }

    void OnDisable()
    {
        Selection.selectionChanged -= OnSelectionChange;
    }

    void OnSelectionChange()
    {
        Repaint();
    }

    void Scan(GameObject g)
    {
        if (g == null) return;

        // MeshFilter
        MeshFilter mf = g.GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null)
        {
            var mesh = mf.sharedMesh;
            vertexCount += mesh.vertexCount;
            triangleCount += mesh.triangles.Length / 3;
            submeshCount += mesh.subMeshCount;
        }

        // SkinnedMeshRenderer
        SkinnedMeshRenderer smr = g.GetComponent<SkinnedMeshRenderer>();
        if (smr != null && smr.sharedMesh != null)
        {
            var mesh = smr.sharedMesh;
            vertexCount += mesh.vertexCount;
            triangleCount += mesh.triangles.Length / 3;
            submeshCount += mesh.subMeshCount;
        }

        // Children
        foreach (Transform child in g.transform)
        {
            Scan(child.gameObject);
        }
    }

    void OnGUI()
    {
        vertexCount = 0;
        submeshCount = 0;
        triangleCount = 0;

        EditorGUILayout.Space(10);

        if (Selection.activeGameObject == null)
        {
            EditorGUILayout.HelpBox("No object selected. Please select a GameObject in the hierarchy.", MessageType.Info);
            return;
        }

        GameObject g = Selection.activeGameObject;
        Scan(g);

        EditorGUILayout.LabelField("Mesh Information", EditorStyles.boldLabel);
        EditorGUILayout.Space(5);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Selected Object:", g.name);
        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField("Vertices:", vertexCount.ToString("N0"));
        EditorGUILayout.LabelField("Triangles:", triangleCount.ToString("N0"));
        EditorGUILayout.LabelField("SubMeshes:", submeshCount.ToString());
        EditorGUILayout.EndVertical();
    }
}