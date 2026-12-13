using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_CodeMesh : MonoBehaviour
{
    [Min(3)] public int sides = 24;
    [Min(0.05f)] public float radius = 0.28f;
    [Min(0.05f)] public float height = 0.55f;
    [Min(0.01f)] public float innerRadius = 0.20f;

    private void OnEnable() => BuildMesh();
    private void OnValidate() => BuildMesh();

    private void BuildMesh()
    {
        sides = Mathf.Max(3, sides);
        innerRadius = Mathf.Clamp(innerRadius, 0.01f, radius - 0.01f);
        Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
        if (mesh == null || mesh.name != "Final_CodeMesh_UVRing")
        {
            mesh = new Mesh { name = "Final_CodeMesh_UVRing" };
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        int ringCount = sides * 2;
        Vector3[] vertices = new Vector3[ringCount * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[sides * 12];

        for (int i = 0; i < sides; i++)
        {
            float t = i / (float)sides;
            float angle = t * Mathf.PI * 2f;
            float c = Mathf.Cos(angle);
            float s = Mathf.Sin(angle);
            int b = i * 2;
            int tIndex = ringCount + i * 2;
            vertices[b] = new Vector3(c * radius, 0f, s * radius);
            vertices[b + 1] = new Vector3(c * innerRadius, 0f, s * innerRadius);
            vertices[tIndex] = new Vector3(c * radius, height, s * radius);
            vertices[tIndex + 1] = new Vector3(c * innerRadius, height, s * innerRadius);
            uv[b] = new Vector2(t, 0f);
            uv[b + 1] = new Vector2(t, 0.35f);
            uv[tIndex] = new Vector2(t, 1f);
            uv[tIndex + 1] = new Vector2(t, 0.65f);
        }

        int ti = 0;
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            int b = i * 2;
            int bn = next * 2;
            int top = ringCount + b;
            int topNext = ringCount + bn;

            AddQuad(triangles, ref ti, b, top, topNext, bn);
            AddQuad(triangles, ref ti, b + 1, bn + 1, topNext + 1, top + 1);
            AddQuad(triangles, ref ti, top, top + 1, topNext + 1, topNext);
            AddQuad(triangles, ref ti, b, bn, bn + 1, b + 1);
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    private static void AddQuad(int[] triangles, ref int index, int a, int b, int c, int d)
    {
        triangles[index++] = a;
        triangles[index++] = b;
        triangles[index++] = c;
        triangles[index++] = a;
        triangles[index++] = c;
        triangles[index++] = d;
    }
}
