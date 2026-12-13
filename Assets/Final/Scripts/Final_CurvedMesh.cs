using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_CurvedMesh : MonoBehaviour
{
    [Min(4)] public int segments = 24;
    [Min(0.1f)] public float radius = 0.72f;
    [Min(0.1f)] public float archHeight = 0.82f;
    [Min(0.01f)] public float width = 0.09f;

    private void OnEnable() => BuildMesh();
    private void OnValidate() => BuildMesh();

    private void BuildMesh()
    {
        segments = Mathf.Max(4, segments);
        Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
        if (mesh == null || mesh.name != "Final_CurvedMesh_ProceduralArch")
        {
            mesh = new Mesh { name = "Final_CurvedMesh_ProceduralArch" };
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[segments * 6];
        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float x = Mathf.Lerp(-radius, radius, t);
            float y = Mathf.Sin(t * Mathf.PI) * archHeight;
            int index = i * 2;
            vertices[index] = new Vector3(x, y, -width);
            vertices[index + 1] = new Vector3(x, y, width);
            uv[index] = new Vector2(t, 0f);
            uv[index + 1] = new Vector2(t, 1f);
        }

        int triangleIndex = 0;
        for (int i = 0; i < segments; i++)
        {
            int current = i * 2;
            int next = (i + 1) * 2;
            triangles[triangleIndex++] = current;
            triangles[triangleIndex++] = next;
            triangles[triangleIndex++] = next + 1;
            triangles[triangleIndex++] = current;
            triangles[triangleIndex++] = next + 1;
            triangles[triangleIndex++] = current + 1;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
