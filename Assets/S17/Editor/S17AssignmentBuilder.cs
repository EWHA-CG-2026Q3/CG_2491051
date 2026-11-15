using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class S17AssignmentBuilder
{
    private const string Root = "Assets/S17";
    private const string Materials = Root + "/Materials";
    private const string Meshes = Root + "/Meshes";
    private const string Textures = Root + "/Textures";
    private const string Screenshots = Root + "/Screenshots";
    private const string Practice = Root + "/Practice";
    private const string ScenePath = Root + "/S17_Texture_Assignment.unity";
    private const string GridPath = Textures + "/S17_Grid.png";

    [InitializeOnLoadMethod]
    private static void BuildOnceAfterImport()
    {
        EditorApplication.delayCall += () =>
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                BuildAssignmentScene();
            }
        };
    }

    [MenuItem("CG/S17/Build Assignment Scene")]
    public static void BuildAssignmentScene()
    {
        EnsureFolders();

        Shader finalShader = Shader.Find("CG/S17_MyTexture");
        Shader b2Shader = Shader.Find("CG/S17_Mission_B2");
        Shader quarterShader = Shader.Find("CG/S17_Mission_Quarter");
        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        if (finalShader == null || b2Shader == null || quarterShader == null || litShader == null)
        {
            Debug.LogError("S17 shaders are not ready. Wait for Unity to finish importing, then run the builder again.");
            return;
        }

        Texture2D grid = AssetDatabase.LoadAssetAtPath<Texture2D>(GridPath);
        if (grid == null)
        {
            Debug.LogError("The common S17 grid texture is missing: " + GridPath);
            return;
        }
        Material finalMaterial = CreateTextureMaterial(
            Materials + "/Mat_S17_MyTexture.mat", finalShader, grid);
        CreateTextureMaterial(
            Practice + "/Mat_S17_Mission_B2.mat", b2Shader, grid);
        CreateTextureMaterial(
            Practice + "/Mat_S17_Mission_Quarter.mat", quarterShader, grid);

        Material floor = CreateLitMaterial(
            Materials + "/Mat_S17_Floor.mat",
            new Color(0.025f, 0.035f, 0.07f, 1f), 0.38f, 0.8f);
        Material pedestal = CreateLitMaterial(
            Materials + "/Mat_S17_Pedestal.mat",
            new Color(0.08f, 0.11f, 0.18f, 1f), 0.65f, 0.72f);
        Material rim = CreateLitMaterial(
            Materials + "/Mat_S17_PedestalRim.mat",
            new Color(0.24f, 0.32f, 0.48f, 1f), 0.55f, 0.9f);

        Mesh customMesh = CreateDiamondWithoutUV();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "S17_Texture_Assignment";
        ConfigureEnvironment();
        CreateLighting();
        CreateCube("S17_Floor", new Vector3(0f, -0.05f, 0.4f), new Vector3(13f, 0.16f, 7f), floor);

        float[] xs = { -3.55f, 0f, 3.55f };
        for (int i = 0; i < xs.Length; i++)
        {
            CreatePedestal(xs[i], pedestal, rim);
        }

        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "S17_D3_Quad";
        quad.transform.position = new Vector3(xs[0], 2.12f, 0f);
        quad.transform.localScale = Vector3.one * 2.35f;
        quad.GetComponent<Renderer>().sharedMaterial = finalMaterial;

        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "S17_D3_Sphere";
        sphere.transform.position = new Vector3(xs[1], 2.0f, 0f);
        sphere.transform.localScale = Vector3.one * 2.15f;
        sphere.transform.rotation = Quaternion.Euler(0f, 18f, 0f);
        sphere.GetComponent<Renderer>().sharedMaterial = finalMaterial;

        GameObject diamond = new GameObject("S17_D3_MyMesh_Diamond_NoUV");
        MeshFilter filter = diamond.AddComponent<MeshFilter>();
        MeshRenderer renderer = diamond.AddComponent<MeshRenderer>();
        filter.sharedMesh = customMesh;
        renderer.sharedMaterial = finalMaterial;
        diamond.transform.SetPositionAndRotation(
            new Vector3(xs[2], 2.15f, 0f), Quaternion.Euler(6f, 28f, -8f));
        diamond.transform.localScale = Vector3.one * 1.38f;

        Camera camera = CreateCamera();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        RenderScreenshot(camera);

        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        EditorGUIUtility.PingObject(Selection.activeObject);
        Debug.Log("S17 assignment scene built successfully: " + ScenePath);
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "S17");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Meshes");
        EnsureFolder(Root, "Textures");
        EnsureFolder(Root, "Screenshots");
        EnsureFolder(Root, "Practice");
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static Material CreateTextureMaterial(string path, Shader shader, Texture2D texture)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.SetTexture("_BaseMap", texture);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateLitMaterial(string path, Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Mesh CreateDiamondWithoutUV()
    {
        string path = Meshes + "/S17_MyMesh_Diamond_NoUV.asset";
        AssetDatabase.DeleteAsset(path);
        Mesh mesh = new Mesh { name = "S17_MyMesh_Diamond_NoUV" };
        mesh.vertices = new[]
        {
            new Vector3(0f, 1.45f, 0f),
            new Vector3(0f, -1.45f, 0f),
            new Vector3(-1.05f, 0f, 0f),
            new Vector3(0f, 0f, 1.05f),
            new Vector3(1.05f, 0f, 0f),
            new Vector3(0f, 0f, -1.05f)
        };
        mesh.triangles = new[]
        {
            0, 3, 2, 0, 4, 3, 0, 5, 4, 0, 2, 5,
            1, 2, 3, 1, 3, 4, 1, 4, 5, 1, 5, 2
        };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static void ConfigureEnvironment()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.18f, 0.2f, 0.25f);
        RenderSettings.ambientIntensity = 0.75f;
        RenderSettings.fog = false;
    }

    private static void CreateLighting()
    {
        GameObject key = new GameObject("S17 Key Light");
        Light light = key.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(0.72f, 0.82f, 1f);
        light.intensity = 1.15f;
        light.shadows = LightShadows.Soft;
        key.transform.rotation = Quaternion.Euler(42f, -25f, 0f);

        GameObject fill = new GameObject("S17 Fill Light");
        Light fillLight = fill.AddComponent<Light>();
        fillLight.type = LightType.Point;
        fillLight.range = 12f;
        fillLight.intensity = 330f;
        fillLight.color = new Color(1f, 0.72f, 0.48f);
        fill.transform.position = new Vector3(-4f, 4f, -2.5f);
    }

    private static void CreatePedestal(float x, Material pedestal, Material rim)
    {
        CreateCube("S17_Pedestal_" + x, new Vector3(x, 0.45f, 0f), new Vector3(3.05f, 0.78f, 2.05f), pedestal);
        CreateCube("S17_PedestalRim_" + x, new Vector3(x, 0.89f, 0f), new Vector3(3.18f, 0.09f, 2.18f), rim);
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

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.025f, 0.025f, 0.032f, 1f);
        camera.fieldOfView = 43f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.allowHDR = true;
        camera.allowMSAA = true;
        cameraObject.transform.position = new Vector3(0f, 2.9f, -11.8f);
        cameraObject.transform.rotation = Quaternion.LookRotation(
            new Vector3(0f, 1.65f, 0f) - cameraObject.transform.position);
        return camera;
    }

    private static void RenderScreenshot(Camera camera)
    {
        const int width = 1920;
        const int height = 1080;
        string assetPath = Screenshots + "/S17_GameView_D3.png";
        string fullPath = Path.GetFullPath(assetPath);
        RenderTexture renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
        {
            antiAliasing = 4
        };
        renderTexture.Create();
        RenderTexture previous = RenderTexture.active;
        camera.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;
        camera.Render();
        Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
        screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenshot.Apply();
        File.WriteAllBytes(fullPath, screenshot.EncodeToPNG());
        camera.targetTexture = null;
        RenderTexture.active = previous;
        Object.DestroyImmediate(renderTexture);
        Object.DestroyImmediate(screenshot);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
    }

}
