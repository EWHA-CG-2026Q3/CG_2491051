using System;
using System.IO;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

public static class S23AssignmentBuilder
{
    private const string Root = "Assets/S23";
    private const string Materials = Root + "/Materials";
    private const string Meshes = Root + "/Meshes";
    private const string Textures = Root + "/Textures";
    private const string Screenshots = Root + "/Screenshots";
    private const string ScenePath = Root + "/S23_CurvesAndSurfaces.unity";
    private const string LeafTexturePath = Textures + "/S23_LeafVeins.asset";
    private const string CanopyTexturePath = Textures + "/S23_CanopyWeave.asset";
    private const string PavilionPrefabPath = "Assets/ThirdParty/IGBlocks/Pavilion/Prefabs/Pavilion.prefab";

    [InitializeOnLoadMethod]
    private static void BuildOnceAfterImport()
    {
        EditorApplication.delayCall += () =>
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null &&
                Shader.Find("CG/S23_ToonOutlineVertexColor") != null)
            {
                BuildAssignmentScene();
            }
        };
    }

    [MenuItem("CG/S23/Build Complete Assignment")]
    public static void BuildAssignmentScene()
    {
        EnsureFolders();

        Shader combinedShader = Shader.Find("CG/S23_ToonOutlineVertexColor");
        Shader toonShader = Shader.Find("CG/S20_Toon_Finish");
        Shader outlineShader = Shader.Find("CG/S20_Outline_Finish");
        Shader vertexColorShader = Shader.Find("CG/S20_VertexColor_Finish");
        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        if (combinedShader == null || toonShader == null || outlineShader == null ||
            vertexColorShader == null || litShader == null)
        {
            Debug.LogError("S23 shaders are still importing. Run CG > S23 > Build Complete Assignment again after compilation finishes.");
            return;
        }

        Texture2D leafTexture = CreateLeafTexture();
        Texture2D canopyTexture = CreateCanopyTexture();
        Material leafMaterial = CreateCombinedMaterial(
            Materials + "/Mat_S23_Leaf.mat", leafTexture,
            new Color(0.68f, 0.94f, 0.45f), new Color(0.08f, 0.2f, 0.04f),
            new Color(0.015f, 0.045f, 0.01f), 0.012f);
        Material canopyMaterial = CreateCombinedMaterial(
            Materials + "/Mat_S23_Canopy.mat", canopyTexture,
            new Color(0.9f, 0.64f, 0.24f), new Color(0.12f, 0.08f, 0.035f),
            new Color(0.04f, 0.02f, 0.008f), 0.018f);
        Material combinedMaterial = CreateCombinedMaterial(
            Materials + "/Mat_S23_Combined_OneSlot.mat", Texture2D.whiteTexture,
            new Color(0.72f, 0.96f, 1f), new Color(0.025f, 0.14f, 0.2f),
            new Color(0.005f, 0.012f, 0.02f), 0.035f);

        Material vineMaterial = CreateLitMaterial(
            Materials + "/Mat_S23_Vine.mat", new Color(0.025f, 0.26f, 0.08f), 0.05f, 0.5f);
        Material supportMaterial = CreateLitMaterial(
            Materials + "/Mat_S23_CanopySupport.mat", new Color(0.12f, 0.065f, 0.025f), 0.65f, 0.55f);
        Material groundMaterial = CreateLitMaterial(
            Materials + "/Mat_S23_Ground.mat", new Color(0.035f, 0.05f, 0.045f), 0.08f, 0.25f);
        Material pedestalMaterial = CreateLitMaterial(
            Materials + "/Mat_S23_Pedestal.mat", new Color(0.08f, 0.11f, 0.14f), 0.35f, 0.62f);
        Material toonMaterial = CreateSimpleMaterial(
            Materials + "/Mat_S20_Toon_Finish.mat", toonShader, new Color(0.08f, 0.82f, 0.95f));
        Material outlineMaterial = CreateSimpleMaterial(
            Materials + "/Mat_S20_Outline_Finish.mat", outlineShader, Color.white);
        Material vertexMaterial = CreateSimpleMaterial(
            Materials + "/Mat_S20_VertexColor_Finish.mat", vertexColorShader, Color.white);

        Mesh coloredSphere = CreateVertexColoredSphere();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "S23_CurvesAndSurfaces";
        ConfigureEnvironment();
        CreateLighting();
        CreateCube("S23_Ground", new Vector3(0f, -0.15f, 0f), new Vector3(30f, 0.25f, 30f), groundMaterial);

        Bounds pavilionBounds = CreatePavilionWithoutRoof();
        float canopyBase = pavilionBounds.max.y + 0.25f;
        Vector3[] canopyCorners =
        {
            new Vector3(-5.1f, canopyBase + 0.65f, -3.9f),
            new Vector3(5.1f, canopyBase + 3.0f, -3.9f),
            new Vector3(-5.1f, canopyBase + 3.0f, 3.9f),
            new Vector3(5.1f, canopyBase + 0.65f, 3.9f)
        };
        CreateBilinearPatch(
            "S23_Pavilion_Canopy_BilinearPatch", null, canopyCorners, canopyMaterial, 24, 18,
            new Color(0.75f, 0.45f, 0.12f), new Color(1f, 0.78f, 0.28f),
            new Color(1f, 0.72f, 0.2f), new Color(0.65f, 0.32f, 0.09f));
        for (int i = 0; i < canopyCorners.Length; i++)
        {
            CreateCylinder(
                "S23_Canopy_Support_" + (i + 1),
                new Vector3(canopyCorners[i].x, canopyCorners[i].y * 0.5f, canopyCorners[i].z),
                new Vector3(0.12f, canopyCorners[i].y * 0.5f, 0.12f), supportMaterial);
        }

        GameObject vines = new GameObject("S23_Vines_SplineExtrude");
        SplineContainer leftVine = CreateVine(
            vines.transform, "S23_Vine_Left_SplineExtrude", vineMaterial, 0.105f,
            new Vector3(-3.55f, 0f, -3.25f),
            new Vector3(-3.8f, 1.2f, -3.1f),
            new Vector3(-3.15f, 2.4f, -3.0f),
            new Vector3(-3.65f, 3.65f, -2.55f),
            new Vector3(-2.95f, 4.8f, -2.1f),
            new Vector3(-3.3f, 6.05f, -1.6f));
        SplineContainer rightVine = CreateVine(
            vines.transform, "S23_Vine_Right_SplineExtrude", vineMaterial, 0.075f,
            new Vector3(3.45f, 0f, 2.85f),
            new Vector3(3.15f, 1.4f, 2.65f),
            new Vector3(3.75f, 2.65f, 2.35f),
            new Vector3(3.05f, 3.9f, 2.0f),
            new Vector3(3.65f, 5.0f, 1.65f),
            new Vector3(3.2f, 6.2f, 1.3f));

        GameObject leaves = new GameObject("S23_Leaves_BilinearPatches");
        CreateLeavesAlongSpline(leftVine, leaves.transform, leafMaterial, new[] { 0.25f, 0.43f, 0.61f, 0.78f }, -1f);
        CreateLeavesAlongSpline(rightVine, leaves.transform, leafMaterial, new[] { 0.31f, 0.52f, 0.72f, 0.88f }, 1f);

        CreateShaderComparison(coloredSphere, toonMaterial, outlineMaterial, vertexMaterial,
            combinedMaterial, pedestalMaterial);
        // Keep the shader comparison display visible in the default assignment view.
        SetShaderComparisonDisplayActive(true);

        Camera camera = CreateCamera();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Shader.WarmupAllShaders();
        RenderScreenshot(camera, Screenshots + "/S23_01_Overview.png",
            new Vector3(0f, 3.1f, -14f), new Vector3(0f, 3.0f, 0f), 43f);
        RenderScreenshot(camera, Screenshots + "/S23_02_Canopy_Underside.png",
            new Vector3(0f, 2.15f, -5.8f), new Vector3(0f, canopyBase + 1.25f, 0.35f), 58f);
        RenderScreenshot(camera, Screenshots + "/S23_03_Leaf_Texture.png",
            new Vector3(-7.8f, 4.3f, -7.3f), new Vector3(-3.4f, 3.5f, -2.5f), 38f);
        RenderScreenshot(camera, Screenshots + "/S23_04_Shader_Comparison.png",
            new Vector3(0f, 2.6f, -14.2f), new Vector3(0f, 1.55f, -7.0f), 42f);

        SetCameraPose(camera, new Vector3(0f, 3.1f, -14f), new Vector3(0f, 3.0f, 0f), 43f);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        EditorGUIUtility.PingObject(Selection.activeObject);
        Debug.Log("S23 assignment built successfully: " + ScenePath);
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "S23");
        EnsureFolder(Root, "Scripts");
        EnsureFolder(Root, "Shaders");
        EnsureFolder(Root, "Editor");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Textures");
        EnsureFolder(Root, "Meshes");
        EnsureFolder(Root, "Screenshots");
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static Texture2D CreateLeafTexture()
    {
        AssetDatabase.DeleteAsset(LeafTexturePath);
        const int size = 256;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = "S23_LeafVeins",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            float v = y / (size - 1f);
            for (int x = 0; x < size; x++)
            {
                float u = x / (size - 1f);
                float centerVein = Mathf.Exp(-Mathf.Pow((u - 0.5f) * 42f, 2f));
                float sideVeins = Mathf.Exp(-Mathf.Pow((Mathf.Abs(u - 0.5f) - Mathf.Abs(v - 0.5f) * 0.72f) * 65f, 2f));
                float noise = 0.035f * Mathf.Sin(u * 75f + v * 31f) * Mathf.Sin(v * 83f);
                float edgeShade = Mathf.SmoothStep(0.45f, 0.08f, Mathf.Abs(u - 0.5f));
                Color baseColor = Color.Lerp(new Color(0.025f, 0.18f, 0.035f), new Color(0.14f, 0.52f, 0.08f), v);
                baseColor *= 0.75f + 0.25f * edgeShade + noise;
                baseColor += new Color(0.18f, 0.34f, 0.07f) * Mathf.Clamp01(centerVein + sideVeins * 0.42f);
                pixels[y * size + x] = new Color(baseColor.r, baseColor.g, baseColor.b, 1f);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        AssetDatabase.CreateAsset(texture, LeafTexturePath);
        return texture;
    }

    private static Texture2D CreateCanopyTexture()
    {
        AssetDatabase.DeleteAsset(CanopyTexturePath);
        const int size = 256;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = "S23_CanopyWeave",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float weaveA = Mathf.Pow(Mathf.Abs(Mathf.Sin((x + y) * 0.18f)), 14f);
                float weaveB = Mathf.Pow(Mathf.Abs(Mathf.Sin((x - y) * 0.18f)), 14f);
                float weave = Mathf.Clamp01(weaveA + weaveB);
                pixels[y * size + x] = Color.Lerp(
                    new Color(0.30f, 0.12f, 0.025f, 1f),
                    new Color(0.95f, 0.52f, 0.12f, 1f), weave * 0.55f);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        AssetDatabase.CreateAsset(texture, CanopyTexturePath);
        return texture;
    }

    private static Material CreateCombinedMaterial(string path, Texture texture, Color baseColor,
        Color shadeColor, Color outlineColor, float outlineWidth)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("CG/S23_ToonOutlineVertexColor"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = Shader.Find("CG/S23_ToonOutlineVertexColor");
        material.SetTexture("_BaseMap", texture);
        material.SetColor("_BaseColor", baseColor);
        material.SetColor("_ShadeColor", shadeColor);
        material.SetColor("_OutlineColor", outlineColor);
        material.SetFloat("_OutlineWidth", outlineWidth);
        material.SetFloat("_Steps", 3f);
        material.SetFloat("_VertexColorStrength", 0.72f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateLitMaterial(string path, Color color, float metallic, float smoothness)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = Shader.Find("Universal Render Pipeline/Lit");
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateSimpleMaterial(string path, Shader shader, Color color)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_OutlineColor")) material.SetColor("_OutlineColor", new Color(0.004f, 0.01f, 0.015f));
        if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", 0.04f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Bounds CreatePavilionWithoutRoof()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PavilionPrefabPath);
        if (prefab == null)
        {
            Debug.LogError("Pavilion prefab is missing: " + PavilionPrefabPath);
            return new Bounds(Vector3.zero, new Vector3(8f, 4f, 6f));
        }

        GameObject pavilion = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        pavilion.name = "S23_Pavilion_RoofReplaced";
        foreach (Transform child in pavilion.GetComponentsInChildren<Transform>(true))
        {
            if (child != pavilion.transform && child.name.IndexOf("Roof", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                child.gameObject.SetActive(false);
            }
        }

        Bounds bounds = CalculateBounds(pavilion);
        float scale = 8.2f / Mathf.Max(bounds.size.x, bounds.size.z);
        pavilion.transform.localScale = pavilion.transform.localScale * scale;
        bounds = CalculateBounds(pavilion);
        pavilion.transform.position += new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z + 0.35f);
        return CalculateBounds(pavilion);
    }

    private static Bounds CalculateBounds(GameObject root)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(false);
        if (renderers.Length == 0) return new Bounds(root.transform.position, Vector3.one);
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    private static GameObject CreateBilinearPatch(string name, Transform parent, Vector3[] corners,
        Material material, int uSegments, int vSegments,
        Color color00, Color color10, Color color01, Color color11)
    {
        GameObject root = new GameObject(name);
        if (parent != null) root.transform.SetParent(parent, true);
        Transform[] cornerTransforms = new Transform[4];
        string[] names = { "Corner00", "Corner10", "Corner01", "Corner11" };
        for (int i = 0; i < 4; i++)
        {
            GameObject corner = new GameObject(names[i]);
            corner.transform.SetParent(root.transform, true);
            corner.transform.position = corners[i];
            cornerTransforms[i] = corner.transform;
        }

        S23_BilinearPatch patch = root.AddComponent<S23_BilinearPatch>();
        patch.corner00 = cornerTransforms[0];
        patch.corner10 = cornerTransforms[1];
        patch.corner01 = cornerTransforms[2];
        patch.corner11 = cornerTransforms[3];
        patch.uSegments = uSegments;
        patch.vSegments = vSegments;
        patch.color00 = color00;
        patch.color10 = color10;
        patch.color01 = color01;
        patch.color11 = color11;
        root.GetComponent<MeshRenderer>().sharedMaterial = material;
        patch.BuildMesh();
        return root;
    }

    private static SplineContainer CreateVine(Transform parent, string name, Material material,
        float radius, params Vector3[] points)
    {
        GameObject vine = new GameObject(name);
        vine.transform.SetParent(parent, false);
        SplineContainer container = vine.AddComponent<SplineContainer>();
        float3[] knotPositions = new float3[points.Length];
        for (int i = 0; i < points.Length; i++) knotPositions[i] = new float3(points[i].x, points[i].y, points[i].z);
        container.Spline = new Spline(knotPositions, TangentMode.AutoSmooth, false);

        SplineExtrude extrude = vine.AddComponent<SplineExtrude>();
        extrude.Container = container;
        extrude.Radius = radius;
        extrude.Sides = 10;
        extrude.SegmentsPerUnit = 8f;
        extrude.Capped = true;
        extrude.RebuildOnSplineChange = true;
        extrude.Rebuild();
        vine.GetComponent<MeshRenderer>().sharedMaterial = material;
        return container;
    }

    private static void CreateLeavesAlongSpline(SplineContainer spline, Transform parent,
        Material material, float[] positions, float sideSign)
    {
        for (int i = 0; i < positions.Length; i++)
        {
            if (!spline.Evaluate(positions[i], out float3 p, out float3 t, out float3 upValue)) continue;
            Vector3 point = new Vector3(p.x, p.y, p.z);
            Vector3 tangent = new Vector3(t.x, t.y, t.z).normalized;
            Vector3 up = new Vector3(upValue.x, upValue.y, upValue.z).normalized;
            Vector3 side = Vector3.Cross(up, tangent).normalized * sideSign;
            if (side.sqrMagnitude < 0.1f) side = Vector3.right * sideSign;
            Vector3 leafDirection = (side * 0.9f + tangent * 0.35f).normalized;
            Vector3 across = Vector3.Cross(leafDirection, up).normalized;
            float length = 1.15f + 0.16f * (i % 2);
            float width = 0.75f + 0.08f * (i % 3);
            Vector3 basePoint = point + side * 0.06f;
            Vector3 tip = basePoint + leafDirection * length + up * (0.12f + 0.06f * i);
            Vector3[] corners =
            {
                basePoint - across * width * 0.46f,
                basePoint + across * width * 0.46f,
                tip - across * width * 0.035f,
                tip + across * width * 0.035f
            };
            CreateBilinearPatch(
                "S23_Leaf_" + spline.name + "_" + (i + 1), parent, corners, material, 12, 8,
                new Color(0.48f, 0.75f, 0.3f), new Color(0.3f, 0.62f, 0.16f),
                new Color(0.16f, 0.42f, 0.08f), new Color(0.2f, 0.5f, 0.1f));
        }
    }

    private static Mesh CreateVertexColoredSphere()
    {
        string path = Meshes + "/S23_VertexColorSphere.asset";
        AssetDatabase.DeleteAsset(path);
        GameObject temporary = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Mesh mesh = UnityEngine.Object.Instantiate(temporary.GetComponent<MeshFilter>().sharedMesh);
        mesh.name = "S23_VertexColorSphere";
        Vector3[] vertices = mesh.vertices;
        Color[] colors = new Color[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 n = vertices[i].normalized;
            float height = n.y * 0.5f + 0.5f;
            float band = Mathf.SmoothStep(0.25f, 0.8f, height);
            colors[i] = Color.Lerp(new Color(0.03f, 0.25f, 0.45f), new Color(0.1f, 0.95f, 0.8f), band);
        }
        mesh.colors = colors;
        UnityEngine.Object.DestroyImmediate(temporary);
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static void CreateShaderComparison(Mesh mesh, Material toon, Material outline,
        Material vertex, Material combined, Material pedestal)
    {
        GameObject display = new GameObject("S23_ShaderComparison_Display");
        GameObject legacyPedestal = CreateCube("S23_ShaderDemo_Legacy_Pedestal", new Vector3(-2.45f, 0.35f, -7.1f),
            new Vector3(3.3f, 0.65f, 2.5f), pedestal);
        GameObject combinedPedestal = CreateCube("S23_ShaderDemo_Combined_Pedestal", new Vector3(2.45f, 0.35f, -7.1f),
            new Vector3(3.3f, 0.65f, 2.5f), pedestal);
        legacyPedestal.transform.SetParent(display.transform, true);
        combinedPedestal.transform.SetParent(display.transform, true);

        GameObject legacy = new GameObject("S23_Legacy_ThreeMaterials_UnexpectedOverlap");
        legacy.transform.position = new Vector3(-2.45f, 1.65f, -7.1f);
        legacy.transform.localScale = Vector3.one * 1.65f;
        legacy.transform.SetParent(display.transform, true);
        legacy.AddComponent<MeshFilter>().sharedMesh = mesh;
        legacy.AddComponent<MeshRenderer>().sharedMaterials = new[] { toon, outline, vertex };

        GameObject oneSlot = new GameObject("S23_Combined_TwoPass_OneMaterialSlot");
        oneSlot.transform.position = new Vector3(2.45f, 1.65f, -7.1f);
        oneSlot.transform.localScale = Vector3.one * 1.65f;
        oneSlot.transform.SetParent(display.transform, true);
        oneSlot.AddComponent<MeshFilter>().sharedMesh = mesh;
        oneSlot.AddComponent<MeshRenderer>().sharedMaterial = combined;

    }

    private static void SetShaderComparisonDisplayActive(bool active)
    {
        GameObject display = GameObject.Find("S23_ShaderComparison_Display");
        if (display != null)
            display.SetActive(active);
    }

    private static void ConfigureEnvironment()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.18f, 0.22f, 0.24f);
        RenderSettings.ambientIntensity = 0.78f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.035f, 0.055f, 0.065f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.012f;
    }

    private static void CreateLighting()
    {
        GameObject key = new GameObject("S23_Key_Light");
        Light keyLight = key.AddComponent<Light>();
        keyLight.type = LightType.Directional;
        keyLight.color = new Color(1f, 0.82f, 0.58f);
        keyLight.intensity = 1.35f;
        keyLight.shadows = LightShadows.Soft;
        key.transform.rotation = Quaternion.Euler(42f, -32f, 0f);

        GameObject fill = new GameObject("S23_Fill_Light");
        Light fillLight = fill.AddComponent<Light>();
        fillLight.type = LightType.Point;
        fillLight.color = new Color(0.28f, 0.62f, 1f);
        fillLight.intensity = 520f;
        fillLight.range = 18f;
        fill.transform.position = new Vector3(-5f, 6f, -4f);
    }

    private static Camera CreateCamera()
    {
        GameObject player = new GameObject("Player_SceneWalker");
        player.transform.position = new Vector3(0f, 1.5f, -13.5f);
        player.transform.rotation = Quaternion.identity;

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.30f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        controller.stepOffset = 0.3f;

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cameraObject.transform.localRotation = Quaternion.identity;
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.018f, 0.028f, 0.035f);
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.allowHDR = true;
        camera.allowMSAA = true;

        SceneWalker walker = player.AddComponent<SceneWalker>();
        walker.cameraTransform = cameraObject.transform;
        walker.moveSpeed = 2.5f;
        walker.runMultiplier = 2f;
        walker.lookSensitivity = 0.1f;

        // Start with the same forward presentation view used by the earlier practical scenes.
        SetCameraPose(camera, new Vector3(0f, 3.1f, -13.5f), new Vector3(0f, 3.1f, 0f), 43f);
        return camera;
    }

    private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gameObject.name = name;
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;
        gameObject.GetComponent<Renderer>().sharedMaterial = material;
        return gameObject;
    }

    private static GameObject CreateCylinder(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        gameObject.name = name;
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;
        gameObject.GetComponent<Renderer>().sharedMaterial = material;
        return gameObject;
    }

    private static void SetCameraPose(Camera camera, Vector3 position, Vector3 target, float fieldOfView)
    {
        camera.transform.position = position;
        camera.transform.rotation = Quaternion.LookRotation(target - position);
        camera.fieldOfView = fieldOfView;
    }

    private static void RenderScreenshot(Camera camera, string assetPath, Vector3 position,
        Vector3 target, float fieldOfView)
    {
        SetCameraPose(camera, position, target, fieldOfView);
        const int width = 1920;
        const int height = 1080;
        var renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
        {
            antiAliasing = 4
        };
        renderTexture.Create();
        RenderTexture previous = RenderTexture.active;
        camera.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;
        camera.Render();
        camera.Render();
        var screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
        screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenshot.Apply();
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        File.WriteAllBytes(Path.Combine(projectRoot, assetPath), screenshot.EncodeToPNG());
        camera.targetTexture = null;
        RenderTexture.active = previous;
        UnityEngine.Object.DestroyImmediate(renderTexture);
        UnityEngine.Object.DestroyImmediate(screenshot);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
    }
}
