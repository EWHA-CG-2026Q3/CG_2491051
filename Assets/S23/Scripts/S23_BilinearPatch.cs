using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class S23_BilinearPatch : MonoBehaviour
{
    [Header("Four corners (local order: 00, 10, 01, 11)")]
    public Transform corner00;
    public Transform corner10;
    public Transform corner01;
    public Transform corner11;

    [Header("Grid resolution")]
    [Range(1, 40)] public int uSegments = 12;
    [Range(1, 40)] public int vSegments = 12;

    [Header("Vertex colors")]
    public Color color00 = Color.white;
    public Color color10 = Color.white;
    public Color color01 = Color.white;
    public Color color11 = Color.white;

    [SerializeField, HideInInspector] private Mesh generatedMesh;

    public void BuildMesh()
    {
        if (corner00 == null || corner10 == null || corner01 == null || corner11 == null)
        {
            return;
        }

        int uCount = Mathf.Max(1, uSegments) + 1;
        int vCount = Mathf.Max(1, vSegments) + 1;
        int vertexCount = uCount * vCount;
        var vertices = new Vector3[vertexCount];
        var normals = new Vector3[vertexCount];
        var uv = new Vector2[vertexCount];
        var colors = new Color[vertexCount];

        Vector3 p00 = transform.InverseTransformPoint(corner00.position);
        Vector3 p10 = transform.InverseTransformPoint(corner10.position);
        Vector3 p01 = transform.InverseTransformPoint(corner01.position);
        Vector3 p11 = transform.InverseTransformPoint(corner11.position);

        for (int j = 0; j < vCount; j++)
        {
            float v = (float)j / (vCount - 1);
            for (int i = 0; i < uCount; i++)
            {
                float u = (float)i / (uCount - 1);
                int index = j * uCount + i;

                // P(u,v) = (1-u)(1-v)P00 + u(1-v)P10 + (1-u)vP01 + uvP11
                vertices[index] =
                    (1f - u) * (1f - v) * p00 +
                    u * (1f - v) * p10 +
                    (1f - u) * v * p01 +
                    u * v * p11;

                Vector3 du = Vector3.Lerp(p10 - p00, p11 - p01, v);
                Vector3 dv = Vector3.Lerp(p01 - p00, p11 - p10, u);
                normals[index] = Vector3.Cross(dv, du).normalized;
                uv[index] = new Vector2(u, v);
                colors[index] = Color.Lerp(
                    Color.Lerp(color00, color10, u),
                    Color.Lerp(color01, color11, u), v);
            }
        }

        var triangles = new int[Mathf.Max(1, uSegments) * Mathf.Max(1, vSegments) * 6];
        int triangleIndex = 0;
        for (int j = 0; j < vCount - 1; j++)
        {
            for (int i = 0; i < uCount - 1; i++)
            {
                int a = j * uCount + i;
                int b = a + 1;
                int c = a + uCount;
                int d = c + 1;
                triangles[triangleIndex++] = a;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = d;
            }
        }

        if (generatedMesh == null)
        {
            generatedMesh = new Mesh { name = name + "_BilinearMesh" };
        }

        generatedMesh.Clear();
        generatedMesh.indexFormat = vertexCount > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        generatedMesh.vertices = vertices;
        generatedMesh.normals = normals;
        generatedMesh.uv = uv;
        generatedMesh.colors = colors;
        generatedMesh.triangles = triangles;
        generatedMesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = generatedMesh;
    }

    private void OnEnable() => BuildMesh();
    private void OnValidate() => BuildMesh();
}
