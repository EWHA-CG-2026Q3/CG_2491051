using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class S26AssignmentBuilder
{
    private const string Root = "Assets/S26";
    private const string Materials = Root + "/Materials";
    private const string Screenshots = Root + "/Screenshots";
    private const string ProBuilderScene = Root + "/S26_ProBuilder.unity";
    private const string LandscapeScene = Root + "/S26_Landscape.unity";

    private static Material _orange;
    private static Material _cyan;
    private static Material _wall;
    private static Material _roof;
    private static Material _blue;
    private static Material _ground;
    private static Material _metal;
    private static Material _darkMetal;
    private static Material _stone;
    private static Material _coal;
    private static Material _fire;

    [MenuItem("CG/S26/Build Assignment")]
    public static void BuildAssignment()
    {
        EnsureFolders();
        CreateMaterials();
        BuildProBuilderScene();
        BuildLandscapeScene();
        CaptureGameView();
        OpenAndPrepareSceneView();
        Debug.Log("[S26] Build complete. Scenes and screenshots are in Assets/S26.");
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "S26");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Screenshots");
        EnsureFolder(Root, "Editor");
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, name);
    }

    private static void CreateMaterials()
    {
        _orange = MakeMaterial("Mat_S26_Pyramid", new Color(0.94f, 0.37f, 0.16f));
        _cyan = MakeMaterial("Mat_S26_Diamond", new Color(0.16f, 0.72f, 0.92f), 0.25f, 0.75f);
        _wall = MakeMaterial("Mat_S26_HouseWall", new Color(0.93f, 0.72f, 0.31f));
        _roof = MakeMaterial("Mat_S26_HouseRoof", new Color(0.58f, 0.12f, 0.10f), 0.05f, 0.45f);
        _blue = MakeMaterial("Mat_S26_Cup", new Color(0.12f, 0.42f, 0.83f), 0.15f, 0.72f);
        _ground = MakeMaterial("Mat_S26_Ground", new Color(0.08f, 0.12f, 0.15f), 0.0f, 0.25f);
        _metal = MakeMaterial("Mat_S26_FireBowl", new Color(0.20f, 0.22f, 0.24f), 0.75f, 0.55f);
        _darkMetal = MakeMaterial("Mat_S26_FireBowlInside", new Color(0.045f, 0.05f, 0.055f), 0.25f, 0.38f);
        _stone = MakeMaterial("Mat_S26_Stone", new Color(0.23f, 0.27f, 0.29f), 0.0f, 0.2f);
        _coal = MakeMaterial("Mat_S26_Coal", new Color(0.025f, 0.022f, 0.020f), 0.0f, 0.18f);
        _fire = MakeMaterial("Mat_S26_Fire", new Color(1.0f, 0.20f, 0.025f), 0.0f, 0.1f, new Color(5.0f, 0.55f, 0.04f));
        AssetDatabase.SaveAssets();
    }

    private static Material MakeMaterial(string name, Color color, float metallic = 0f, float smoothness = 0.35f, Color? emission = null)
    {
        string path = Materials + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }

        material.SetColor("_BaseColor", color);
        material.SetColor("_Color", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Cull")) material.SetFloat("_Cull", 0f);
        if (emission.HasValue)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission.Value);
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void BuildProBuilderScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "S26_ProBuilder";

        CreateLight(new Vector3(-2f, 7f, -5f), Quaternion.Euler(45f, -25f, 0f), 1.25f, new Color(1f, 0.95f, 0.85f));
        CreateLight(new Vector3(5f, 4f, 3f), Quaternion.Euler(45f, 155f, 0f), 0.65f, new Color(0.55f, 0.72f, 1f));

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Display Ground";
        floor.transform.position = new Vector3(0f, -0.18f, 0f);
        floor.transform.localScale = new Vector3(14f, 0.25f, 5.5f);
        floor.GetComponent<Renderer>().sharedMaterial = _ground;

        ProBuilderMesh pyramid = CreatePyramid();
        pyramid.transform.position = new Vector3(-5.1f, 0f, 0f);

        ProBuilderMesh diamond = CreateDiamond();
        diamond.transform.position = new Vector3(-1.8f, 1.45f, 0f);

        ProBuilderMesh house = CreateHouse();
        house.transform.position = new Vector3(1.8f, 0f, 0f);

        ProBuilderMesh cup = CreateCup();
        cup.transform.position = new Vector3(5.1f, 0f, 0f);

        EditorSceneManager.SaveScene(scene, ProBuilderScene);
    }

    private static ProBuilderMesh CreatePyramid()
    {
        List<Vector3> p = new List<Vector3>();
        List<Face> f = new List<Face>();
        Vector3 a = new Vector3(-1.1f, 0f, -1.1f);
        Vector3 b = new Vector3(1.1f, 0f, -1.1f);
        Vector3 c = new Vector3(1.1f, 0f, 1.1f);
        Vector3 d = new Vector3(-1.1f, 0f, 1.1f);
        Vector3 top = new Vector3(0f, 2.65f, 0f);
        AddFace(p, f, 0, 0, a, d, c, b);
        AddFace(p, f, 0, 0, b, a, top);
        AddFace(p, f, 0, 0, c, b, top);
        AddFace(p, f, 0, 0, d, c, top);
        AddFace(p, f, 0, 0, a, d, top);
        return FinishMesh("PB_Pyramid", p, f, _orange);
    }

    private static ProBuilderMesh CreateDiamond()
    {
        List<Vector3> p = new List<Vector3>();
        List<Face> f = new List<Face>();
        Vector3[] upper = Ring4(1.18f, 0.16f);
        Vector3[] lower = Ring4(1.18f, -0.16f);
        Vector3 top = new Vector3(0f, 1.5f, 0f);
        Vector3 bottom = new Vector3(0f, -1.5f, 0f);
        for (int i = 0; i < 4; i++)
        {
            int n = (i + 1) % 4;
            AddFace(p, f, 0, 0, upper[i], upper[n], top);
            AddFace(p, f, 0, 0, lower[n], lower[i], bottom);
            AddFace(p, f, 0, 0, upper[n], upper[i], lower[i], lower[n]);
        }
        return FinishMesh("PB_Diamond", p, f, _cyan);
    }

    private static Vector3[] Ring4(float radius, float y)
    {
        return new[]
        {
            new Vector3(0f, y, -radius), new Vector3(radius, y, 0f),
            new Vector3(0f, y, radius), new Vector3(-radius, y, 0f)
        };
    }

    private static ProBuilderMesh CreateHouse()
    {
        List<Vector3> p = new List<Vector3>();
        List<Face> f = new List<Face>();
        float x = 1.25f, z = 0.9f, y = 1.45f, ridge = 2.35f;
        Vector3 a = new Vector3(-x, 0f, -z), b = new Vector3(x, 0f, -z);
        Vector3 c = new Vector3(x, 0f, z), d = new Vector3(-x, 0f, z);
        Vector3 e = new Vector3(-x, y, -z), g = new Vector3(x, y, -z);
        Vector3 h = new Vector3(x, y, z), i = new Vector3(-x, y, z);
        Vector3 r0 = new Vector3(0f, ridge, -z), r1 = new Vector3(0f, ridge, z);
        AddFace(p, f, 0, 0, a, d, c, b);
        AddFace(p, f, 0, 0, b, a, e, g);
        AddFace(p, f, 0, 0, c, b, g, h);
        AddFace(p, f, 0, 0, d, c, h, i);
        AddFace(p, f, 0, 0, a, d, i, e);
        AddFace(p, f, 0, 0, e, g, r0);
        AddFace(p, f, 0, 0, h, i, r1);
        AddFace(p, f, 1, 0, e, i, r1, r0);
        AddFace(p, f, 1, 0, g, r0, r1, h);
        ProBuilderMesh mesh = FinishMesh("PB_House", p, f, _wall, _roof);
        return mesh;
    }

    private static ProBuilderMesh CreateCup()
    {
        var rings = new List<Vector2>
        {
            new Vector2(0.68f, 0.02f), new Vector2(0.82f, 0.10f), new Vector2(0.82f, 0.22f),
            new Vector2(0.70f, 0.32f), new Vector2(0.78f, 0.48f), new Vector2(1.12f, 1.98f),
            new Vector2(1.18f, 2.10f), new Vector2(0.93f, 2.10f), new Vector2(0.90f, 2.00f),
            new Vector2(0.66f, 0.72f)
        };
        return CreateLathed("PB_Cup", rings, 24, _blue, null, 6);
    }

    private static void BuildLandscapeScene()
    {
        const string sourceScene = "Assets/S25/Scenes/S25_Landscape.unity";
        Scene scene = EditorSceneManager.OpenScene(sourceScene, OpenSceneMode.Single);

        // S26_Landscape starts from the completed S25 scene. Rebuild only the
        // fire bowl with ProBuilder, preserving the pavilion, puddle,
        // reflection probe, smoke and the rest of the S25 environment.
        GameObject oldBowl = GameObject.Find("FireBowl");
        Transform smoke = oldBowl != null ? oldBowl.transform.Find("Fire_Smoke") : null;
        Vector3 bowlPosition = oldBowl != null ? oldBowl.transform.position : new Vector3(0.25f, 2.08f, 1.75f);
        Quaternion bowlRotation = oldBowl != null ? oldBowl.transform.rotation : Quaternion.identity;
        if (smoke != null) smoke.SetParent(null, true);
        if (oldBowl != null) UnityEngine.Object.DestroyImmediate(oldBowl);

        ProBuilderMesh bowl = CreateFireBowl();
        bowl.name = "PB_FireBowl_S26";
        bowl.transform.position = bowlPosition + new Vector3(0f, 0.08f, 0f);
        bowl.transform.rotation = bowlRotation;
        bowl.transform.localScale = Vector3.one * 0.34f;
        CreateFireBowlLegs(bowl.transform);
        if (smoke != null) smoke.SetParent(bowl.transform, true);

        GameObject mainCamera = GameObject.FindWithTag("MainCamera");
        if (mainCamera != null)
        {
            mainCamera.transform.SetParent(null, true);
            mainCamera.transform.position = new Vector3(0.25f, 2.55f, -0.65f);
            mainCamera.transform.rotation = LookAt(mainCamera.transform.position, bowlPosition + new Vector3(0f, 0.35f, 0f));
            Camera camera = mainCamera.GetComponent<Camera>();
            if (camera != null) camera.fieldOfView = 48f;
        }

        EditorSceneManager.SaveScene(scene, LandscapeScene);
    }

    private static ProBuilderMesh CreateFireBowl()
    {
        var rings = new List<Vector2>
        {
            new Vector2(0.55f, 0.34f), new Vector2(0.95f, 0.42f), new Vector2(1.42f, 0.78f),
            new Vector2(1.82f, 1.32f), new Vector2(1.95f, 1.55f), new Vector2(1.95f, 1.66f),
            new Vector2(1.52f, 1.66f), new Vector2(1.40f, 1.50f), new Vector2(0.78f, 0.78f)
        };
        return CreateLathed("PB_FireBowl", rings, 32, _metal, _darkMetal, 6);
    }

    private static void CreateFireBowlLegs(Transform parent)
    {
        for (int i = 0; i < 3; i++)
        {
            float angle = i * 120f;
            float r = 0.78f;
            Vector3 pos = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * r, 0.19f, Mathf.Cos(angle * Mathf.Deg2Rad) * r);
            ProBuilderMesh leg = CreateBoxMesh("PB_FireBowl_Leg_" + (i + 1), new Vector3(0.42f, 0.62f, 0.48f), _metal);
            leg.transform.SetParent(parent, false);
            leg.transform.localPosition = pos;
            leg.transform.localRotation = Quaternion.Euler(10f, angle, 0f);
        }
    }

    private static void CreateCoalsAndFire(Transform parent)
    {
        Vector3[] coalPositions =
        {
            new Vector3(-0.55f, 1.22f, -0.18f), new Vector3(0.15f, 1.18f, -0.45f),
            new Vector3(0.58f, 1.23f, 0.08f), new Vector3(-0.18f, 1.26f, 0.42f),
            new Vector3(0.22f, 1.30f, 0.16f)
        };
        for (int i = 0; i < coalPositions.Length; i++)
        {
            GameObject coal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            coal.name = "Coal_" + (i + 1).ToString("00");
            coal.transform.SetParent(parent, false);
            coal.transform.localPosition = coalPositions[i];
            coal.transform.localScale = new Vector3(0.72f, 0.42f, 0.5f);
            coal.transform.localRotation = Quaternion.Euler(i * 17f, i * 41f, i * 9f);
            coal.GetComponent<Renderer>().sharedMaterial = _coal;
        }

        for (int i = 0; i < 4; i++)
        {
            GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.name = "Fire_Glow_" + (i + 1);
            flame.transform.SetParent(parent, false);
            float a = i * Mathf.PI * 2f / 4f + 0.4f;
            flame.transform.localPosition = new Vector3(Mathf.Sin(a) * 0.38f, 1.48f + i * 0.10f, Mathf.Cos(a) * 0.32f);
            flame.transform.localScale = new Vector3(0.38f, 0.75f + i * 0.16f, 0.38f);
            flame.GetComponent<Renderer>().sharedMaterial = _fire;
        }
    }

    private static ProBuilderMesh CreateLathed(string name, List<Vector2> rings, int segments, Material outer, Material inner, int innerStartRing)
    {
        List<Vector3> p = new List<Vector3>();
        List<Face> f = new List<Face>();
        for (int r = 0; r < rings.Count - 1; r++)
        {
            int submesh = inner != null && r >= innerStartRing ? 1 : 0;
            int smooth = submesh == 0 ? 1 : 2;
            for (int s = 0; s < segments; s++)
            {
                float a0 = s * Mathf.PI * 2f / segments;
                float a1 = (s + 1) * Mathf.PI * 2f / segments;
                Vector3 v0 = Revolve(rings[r], a0);
                Vector3 v1 = Revolve(rings[r], a1);
                Vector3 v2 = Revolve(rings[r + 1], a1);
                Vector3 v3 = Revolve(rings[r + 1], a0);
                AddFace(p, f, submesh, smooth, v0, v1, v2, v3);
            }
        }

        Vector3 bottomCenter = new Vector3(0f, rings[0].y, 0f);
        Vector3 innerCenter = new Vector3(0f, rings[rings.Count - 1].y, 0f);
        for (int s = 0; s < segments; s++)
        {
            float a0 = s * Mathf.PI * 2f / segments;
            float a1 = (s + 1) * Mathf.PI * 2f / segments;
            AddFace(p, f, 0, 0, bottomCenter, Revolve(rings[0], a1), Revolve(rings[0], a0));
            AddFace(p, f, inner != null ? 1 : 0, 0, innerCenter, Revolve(rings[rings.Count - 1], a0), Revolve(rings[rings.Count - 1], a1));
        }
        return inner == null ? FinishMesh(name, p, f, outer) : FinishMesh(name, p, f, outer, inner);
    }

    private static Vector3 Revolve(Vector2 ring, float angle)
    {
        return new Vector3(Mathf.Sin(angle) * ring.x, ring.y, Mathf.Cos(angle) * ring.x);
    }

    private static ProBuilderMesh CreateBoxMesh(string name, Vector3 size, Material material)
    {
        Vector3 h = size * 0.5f;
        Vector3 a = new Vector3(-h.x, -h.y, -h.z), b = new Vector3(h.x, -h.y, -h.z);
        Vector3 c = new Vector3(h.x, -h.y, h.z), d = new Vector3(-h.x, -h.y, h.z);
        Vector3 e = new Vector3(-h.x, h.y, -h.z), g = new Vector3(h.x, h.y, -h.z);
        Vector3 k = new Vector3(h.x, h.y, h.z), i = new Vector3(-h.x, h.y, h.z);
        List<Vector3> p = new List<Vector3>();
        List<Face> f = new List<Face>();
        AddFace(p, f, 0, 0, a, d, c, b);
        AddFace(p, f, 0, 0, e, g, k, i);
        AddFace(p, f, 0, 0, b, a, e, g);
        AddFace(p, f, 0, 0, c, b, g, k);
        AddFace(p, f, 0, 0, d, c, k, i);
        AddFace(p, f, 0, 0, a, d, i, e);
        return FinishMesh(name, p, f, material);
    }

    private static ProBuilderMesh FinishMesh(string name, List<Vector3> positions, List<Face> faces, params Material[] materials)
    {
        ProBuilderMesh mesh = ProBuilderMesh.Create(positions, faces);
        mesh.name = name;
        mesh.GetComponent<MeshRenderer>().sharedMaterials = materials;
        mesh.ToMesh();
        mesh.Refresh();
        return mesh;
    }

    private static void AddFace(List<Vector3> positions, List<Face> faces, int submesh, int smoothing, params Vector3[] vertices)
    {
        int start = positions.Count;
        positions.AddRange(vertices);
        List<int> triangles = new List<int>();
        for (int i = 1; i < vertices.Length - 1; i++)
        {
            triangles.Add(start);
            triangles.Add(start + i);
            triangles.Add(start + i + 1);
        }
        Face face = new Face(triangles) { submeshIndex = submesh, smoothingGroup = smoothing };
        faces.Add(face);
    }

    private static void CreateLight(Vector3 position, Quaternion rotation, float intensity, Color color)
    {
        GameObject go = new GameObject("Directional Light");
        go.transform.position = position;
        go.transform.rotation = rotation;
        Light light = go.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = intensity;
        light.color = color;
        light.shadows = LightShadows.Soft;
    }

    private static Quaternion LookAt(Vector3 from, Vector3 to)
    {
        return Quaternion.LookRotation((to - from).normalized, Vector3.up);
    }

    private static void CaptureGameView()
    {
        Camera camera = Camera.main;
        if (camera == null) throw new InvalidOperationException("S26 Landscape camera was not created.");
        string path = Path.GetFullPath(Screenshots + "/S26_Game_FireBowl.png");
        RenderTexture rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
        camera.targetTexture = rt;
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;
        camera.Render();
        Texture2D image = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        image.Apply();
        File.WriteAllBytes(path, image.EncodeToPNG());
        camera.targetTexture = null;
        RenderTexture.active = previous;
        UnityEngine.Object.DestroyImmediate(rt);
        UnityEngine.Object.DestroyImmediate(image);
        AssetDatabase.ImportAsset(Screenshots + "/S26_Game_FireBowl.png", ImportAssetOptions.ForceUpdate);
    }


    private static void OpenAndPrepareSceneView()
    {
        EditorSceneManager.OpenScene(ProBuilderScene, OpenSceneMode.Single);
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        Selection.objects = roots;
        SceneView sceneView = SceneView.lastActiveSceneView;
        if (sceneView == null)
            sceneView = EditorWindow.GetWindow<SceneView>();
        // The Game tab may still be active after the landscape capture. Focus the
        // SceneView before sampling the editor window, otherwise the saved image
        // can contain the Game tab's "No cameras rendering" message.
        sceneView.Focus();
        sceneView.cameraMode = SceneView.GetBuiltinCameraMode(DrawCameraMode.TexturedWire);
        sceneView.LookAtDirect(new Vector3(0f, 1.1f, 0f), Quaternion.Euler(18f, 180f, 0f), 6.3f);
        sceneView.Repaint();
        EditorApplication.delayCall += () => CaptureSceneViewAfterRepaint(sceneView, 3);
    }

    private static void CaptureSceneViewAfterRepaint(SceneView sceneView, int remainingFrames)
    {
        if (remainingFrames > 0)
        {
            sceneView.Repaint();
            EditorApplication.delayCall += () => CaptureSceneViewAfterRepaint(sceneView, remainingFrames - 1);
            return;
        }

        Rect rect = sceneView.position;
        int width = Mathf.Max(1, Mathf.RoundToInt(rect.width));
        int height = Mathf.Max(1, Mathf.RoundToInt(rect.height));
        Color[] pixels = InternalEditorUtility.ReadScreenPixel(new Vector2(rect.x, rect.y), width, height);
        Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
        image.SetPixels(pixels);
        image.Apply();
        string path = Path.GetFullPath(Screenshots + "/S26_Scene_ShadedWireframe.png");
        File.WriteAllBytes(path, image.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(image);
        AssetDatabase.ImportAsset(Screenshots + "/S26_Scene_ShadedWireframe.png", ImportAssetOptions.ForceUpdate);
        Debug.Log("[S26] Scene View capture saved: " + path);
    }
}
