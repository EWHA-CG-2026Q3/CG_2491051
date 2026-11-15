using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class S16AssignmentBuilder
{
    private const string Root = "Assets/S16";
    private const string Materials = Root + "/Materials";
    private const string Meshes = Root + "/Meshes";
    private const string Textures = Root + "/Textures";
    private const string Screenshots = Root + "/Screenshots";
    private const string ScenePath = Root + "/S16_Shader_Assignment.unity";

    [InitializeOnLoadMethod]
    private static void BuildOnceAfterImport()
    {
        EditorApplication.delayCall += () =>
        {
            string scriptPath = Path.Combine(Application.dataPath, "S16/Editor/S16AssignmentBuilder.cs");
            string sceneFilePath = Path.Combine(Application.dataPath, "S16/S16_Shader_Assignment.unity");
            bool sceneMissing = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null;
            bool builderIsNewer = File.GetLastWriteTimeUtc(scriptPath) > File.GetLastWriteTimeUtc(sceneFilePath);
            if (sceneMissing || builderIsNewer)
            {
                BuildAssignmentScene();
            }
        };
    }

    [MenuItem("CG/S16/Build Assignment Scene")]
    public static void BuildAssignmentScene()
    {
        EnsureFolders();
        DeleteObsoleteBackgroundAsset();
        CopyTargetTexture();

        Shader myCoalShader = Shader.Find("CG/S16_MyCoal");
        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        if (myCoalShader == null || litShader == null)
        {
            Debug.LogError("S16 shaders are not ready. Wait for Unity to finish importing, then run the command again.");
            return;
        }

        Material floor = CreateLitMaterial(
            Materials + "/Mat_S16_Floor.mat",
            new Color(0.018f, 0.026f, 0.055f, 1f), 0.42f, 0.82f);
        Material pedestal = CreateLitMaterial(
            Materials + "/Mat_S16_Pedestal.mat",
            new Color(0.07f, 0.095f, 0.15f, 1f), 0.7f, 0.72f);
        Material rim = CreateLitMaterial(
            Materials + "/Mat_S16_PedestalRim.mat",
            new Color(0.12f, 0.24f, 0.36f, 1f), 0.65f, 0.92f);

        Material targetCoal = CreateTargetCoalMaterial(litShader);
        Material myCoalMaterial = CreateMyCoalMaterial(
            Materials + "/Mat_S16_MyCoal.mat",
            myCoalShader,
            new Color(0.015f, 0.012f, 0.01f, 1f),
            new Color(2.4f, 0.55f, 0.04f, 1f));
        Material magentaCoal = CreateMyCoalMaterial(
            Materials + "/Mat_S16_MyCoal_Magenta.mat",
            myCoalShader,
            new Color(0.07f, 0.01f, 0.045f, 1f),
            new Color(4.2f, 0.08f, 2.25f, 1f));
        Material limeCoal = CreateMyCoalMaterial(
            Materials + "/Mat_S16_MyCoal_Lime.mat",
            myCoalShader,
            new Color(0.025f, 0.05f, 0.01f, 1f),
            new Color(1.1f, 4.0f, 0.12f, 1f));

        Mesh diamond = CreateDiamondMesh();
        Mesh tower = CreateTwistedTowerMesh();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "S16_Shader_Assignment";

        ConfigureEnvironment();
        CreateSimpleFloor(floor);
        CreateLighting();
        CreateVolume();

        Camera camera = CreateCamera();

        float[] xs = { -4.35f, -1.45f, 1.5f, 4.4f };
        for (int i = 0; i < xs.Length; i++)
        {
            CreatePedestal(xs[i], pedestal, rim);
        }

        GameObject targetSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        targetSphere.name = "Target_Coal_Sphere";
        targetSphere.transform.SetPositionAndRotation(new Vector3(xs[0], 2.0f, 0f), Quaternion.Euler(0f, 18f, 0f));
        targetSphere.transform.localScale = Vector3.one * 1.55f;
        targetSphere.GetComponent<Renderer>().sharedMaterial = targetCoal;

        GameObject shaderSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shaderSphere.name = "MyCoal_Shader_Sphere";
        shaderSphere.transform.position = new Vector3(xs[1], 2.0f, 0f);
        shaderSphere.transform.localScale = Vector3.one * 1.55f;
        shaderSphere.GetComponent<Renderer>().sharedMaterial = myCoalMaterial;

        GameObject diamondObject = CreateMeshObject(
            "MyMesh_01_Diamond",
            diamond,
            magentaCoal,
            new Vector3(xs[2], 2.05f, 0f),
            Quaternion.Euler(8f, 24f, -8f),
            Vector3.one * 1.12f);

        GameObject towerObject = CreateMeshObject(
            "MyMesh_02_TwistedTower",
            tower,
            limeCoal,
            new Vector3(xs[3], 1.85f, 0f),
            Quaternion.Euler(0f, -18f, 0f),
            Vector3.one * 0.95f);

        AddHaloLight(shaderSphere.transform.position, new Color(1f, 0.22f, 0.03f), 4.5f);
        AddHaloLight(diamondObject.transform.position, new Color(1f, 0.04f, 0.58f), 3.8f);
        AddHaloLight(towerObject.transform.position, new Color(0.48f, 1f, 0.04f), 4.0f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        RenderScreenshot(camera);
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        EditorGUIUtility.PingObject(Selection.activeObject);
        Debug.Log("S16 assignment scene built successfully: " + ScenePath);
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "S16");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Meshes");
        EnsureFolder(Root, "Textures");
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

    private static void DeleteObsoleteBackgroundAsset()
    {
        AssetDatabase.DeleteAsset(Materials + "/Mat_S16_Background.mat");
    }

    private static void CopyTargetTexture()
    {
        const string source = "Assets/ThirdParty/Textures/Lava.jpg";
        string destination = Textures + "/S16_TargetCoal_Lava.jpg";
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(destination) == null)
        {
            AssetDatabase.CopyAsset(source, destination);
            AssetDatabase.ImportAsset(destination, ImportAssetOptions.ForceUpdate);
        }
    }

    private static Material CreateLitMaterial(string path, Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        Material material = LoadOrCreateMaterial(path, shader);
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateTargetCoalMaterial(Shader shader)
    {
        Material material = LoadOrCreateMaterial(Materials + "/Mat_S16_TargetCoal.mat", shader);
        Texture2D lava = AssetDatabase.LoadAssetAtPath<Texture2D>(Textures + "/S16_TargetCoal_Lava.jpg");
        material.SetColor("_BaseColor", new Color(0.055f, 0.045f, 0.042f, 1f));
        material.SetFloat("_Metallic", 0.05f);
        material.SetFloat("_Smoothness", 0.18f);
        material.SetTexture("_BaseMap", lava);
        material.SetTextureScale("_BaseMap", new Vector2(1.6f, 1.6f));
        material.SetTexture("_EmissionMap", lava);
        material.SetTextureScale("_EmissionMap", new Vector2(1.6f, 1.6f));
        material.SetColor("_EmissionColor", new Color(5.2f, 1.25f, 0.08f, 1f));
        material.EnableKeyword("_EMISSION");
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateMyCoalMaterial(string path, Shader shader, Color baseColor, Color emissionColor)
    {
        Material material = LoadOrCreateMaterial(path, shader);
        material.SetColor("_BaseColor", baseColor);
        material.SetColor("_EmissionColor", emissionColor);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material LoadOrCreateMaterial(string path, Shader shader)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }
        return material;
    }

    private static Mesh CreateDiamondMesh()
    {
        string path = Meshes + "/MyMesh_01_Diamond.asset";
        AssetDatabase.DeleteAsset(path);

        Mesh mesh = new Mesh { name = "MyMesh_01_Diamond" };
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

    private static Mesh CreateTwistedTowerMesh()
    {
        string path = Meshes + "/MyMesh_02_TwistedTower.asset";
        AssetDatabase.DeleteAsset(path);

        const int sides = 7;
        const int rings = 9;
        Vector3[] vertices = new Vector3[sides * rings + 2];
        int index = 0;
        for (int ring = 0; ring < rings; ring++)
        {
            float t = ring / (float)(rings - 1);
            float y = Mathf.Lerp(-1.45f, 1.45f, t);
            float radius = 0.78f + Mathf.Sin(t * Mathf.PI) * 0.22f;
            float twist = t * Mathf.PI * 1.35f;
            for (int side = 0; side < sides; side++)
            {
                float angle = side * Mathf.PI * 2f / sides + twist;
                vertices[index++] = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);
            }
        }

        int bottomCenter = index;
        vertices[index++] = new Vector3(0f, -1.45f, 0f);
        int topCenter = index;
        vertices[index] = new Vector3(0f, 1.45f, 0f);

        int sideTriangleCount = (rings - 1) * sides * 2;
        int[] triangles = new int[(sideTriangleCount + sides * 2) * 3];
        int tri = 0;
        for (int ring = 0; ring < rings - 1; ring++)
        {
            for (int side = 0; side < sides; side++)
            {
                int next = (side + 1) % sides;
                int a = ring * sides + side;
                int b = ring * sides + next;
                int c = (ring + 1) * sides + side;
                int d = (ring + 1) * sides + next;
                triangles[tri++] = a; triangles[tri++] = d; triangles[tri++] = c;
                triangles[tri++] = a; triangles[tri++] = b; triangles[tri++] = d;
            }
        }

        for (int side = 0; side < sides; side++)
        {
            int next = (side + 1) % sides;
            triangles[tri++] = bottomCenter;
            triangles[tri++] = next;
            triangles[tri++] = side;

            int top = (rings - 1) * sides;
            triangles[tri++] = topCenter;
            triangles[tri++] = top + side;
            triangles[tri++] = top + next;
        }

        Mesh mesh = new Mesh { name = "MyMesh_02_TwistedTower" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static void ConfigureEnvironment()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.16f, 0.18f);
        RenderSettings.ambientIntensity = 0.7f;
        RenderSettings.fog = false;
    }

    private static void CreateSimpleFloor(Material floor)
    {
        CreateCube("S16_Floor", new Vector3(0f, -0.05f, 0.35f), new Vector3(15f, 0.16f, 7f), floor);
    }

    private static void CreateRoom(Material background, Material floor)
    {
        CreateCube("S16_Floor", new Vector3(0f, -0.05f, 0f), new Vector3(15f, 0.18f, 8f), floor);
        CreateCube("S16_BackWall", new Vector3(0f, 4.1f, 3.2f), new Vector3(16f, 8.2f, 0.22f), background);

        for (int i = -5; i <= 5; i++)
        {
            GameObject line = CreateCube(
                "FloorGuide_" + i,
                new Vector3(i * 1.45f, 0.055f, 0.25f),
                new Vector3(0.015f, 0.01f, 6.4f),
                background);
            line.GetComponent<Renderer>().sharedMaterial = background;
        }
    }

    private static void CreateLighting()
    {
        GameObject key = new GameObject("Key Light");
        Light keyLight = key.AddComponent<Light>();
        keyLight.type = LightType.Directional;
        keyLight.color = new Color(0.58f, 0.72f, 1f);
        keyLight.intensity = 1.15f;
        keyLight.shadows = LightShadows.Soft;
        key.transform.rotation = Quaternion.Euler(42f, -28f, 0f);

        GameObject warm = new GameObject("Warm Fill Light");
        Light warmLight = warm.AddComponent<Light>();
        warmLight.type = LightType.Point;
        warmLight.range = 12f;
        warmLight.intensity = 420f;
        warmLight.color = new Color(1f, 0.42f, 0.18f);
        warm.transform.position = new Vector3(-4.5f, 3.4f, -2f);
    }

    private static void CreateVolume()
    {
        string profilePath = Root + "/S16_PostProcessProfile.asset";
        AssetDatabase.DeleteAsset(profilePath);

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, profilePath);

        Bloom bloom = profile.Add<Bloom>(true);
        bloom.active = true;
        bloom.threshold.Override(0.72f);
        bloom.intensity.Override(1.1f);
        bloom.scatter.Override(0.72f);
        bloom.clamp.Override(15f);

        Tonemapping tonemapping = profile.Add<Tonemapping>(true);
        tonemapping.active = true;
        tonemapping.mode.Override(TonemappingMode.ACES);

        ColorAdjustments adjustments = profile.Add<ColorAdjustments>(true);
        adjustments.active = true;
        adjustments.postExposure.Override(0.05f);
        adjustments.contrast.Override(12f);
        adjustments.saturation.Override(8f);

        Vignette vignette = profile.Add<Vignette>(true);
        vignette.active = true;
        vignette.intensity.Override(0.26f);
        vignette.smoothness.Override(0.72f);

        GameObject volumeObject = new GameObject("S16 Global Volume");
        Volume volume = volumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = profile;
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.035f, 0.035f, 0.042f, 1f);
        camera.fieldOfView = 42f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.allowHDR = true;
        camera.allowMSAA = true;
        cameraObject.transform.position = new Vector3(0f, 2.8f, -13.6f);
        cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 1.55f, 0f) - cameraObject.transform.position);

        UniversalAdditionalCameraData data = cameraObject.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        data.antialiasingQuality = AntialiasingQuality.High;
        return camera;
    }

    private static void CreateTitle()
    {
        CreateLabel("S16  SHADER  LAB", new Vector3(0f, 5.08f, 2.78f), new Color(0.72f, 0.84f, 1f), 0.12f, 88);
        CreateLabel("BASE COLOR  +  EMISSION COLOR", new Vector3(0f, 4.48f, 2.77f), new Color(0.3f, 0.48f, 0.68f), 0.055f, 72);
    }

    private static void CreatePedestal(float x, Material pedestal, Material rim)
    {
        CreateCube("Pedestal_" + x, new Vector3(x, 0.46f, 0f), new Vector3(2.28f, 0.78f, 2.05f), pedestal);
        CreateCube("PedestalRim_" + x, new Vector3(x, 0.89f, 0f), new Vector3(2.42f, 0.09f, 2.18f), rim);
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

    private static GameObject CreateMeshObject(
        string name,
        Mesh mesh,
        Material material,
        Vector3 position,
        Quaternion rotation,
        Vector3 scale)
    {
        GameObject gameObject = new GameObject(name);
        MeshFilter filter = gameObject.AddComponent<MeshFilter>();
        MeshRenderer renderer = gameObject.AddComponent<MeshRenderer>();
        filter.sharedMesh = mesh;
        renderer.sharedMaterial = material;
        gameObject.transform.SetPositionAndRotation(position, rotation);
        gameObject.transform.localScale = scale;
        return gameObject;
    }

    private static void AddHaloLight(Vector3 position, Color color, float intensity)
    {
        GameObject halo = new GameObject("Emission Halo");
        Light light = halo.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 4.2f;
        light.intensity = intensity * 55f;
        light.color = color;
        light.shadows = LightShadows.None;
        halo.transform.position = position + new Vector3(0f, 0.2f, -0.8f);
    }

    private static void CreateLabel(string text, Vector3 position, Color color, float characterSize = 0.052f, int fontSize = 64)
    {
        GameObject label = new GameObject("Label_" + text.Replace(" ", "_"));
        TextMesh mesh = label.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.fontSize = fontSize;
        mesh.characterSize = characterSize;
        mesh.color = color;
        mesh.fontStyle = FontStyle.Bold;
        label.transform.position = position;
    }

    private static void RenderScreenshot(Camera camera)
    {
        const int width = 1920;
        const int height = 1080;
        string assetPath = Screenshots + "/S16_GameView.png";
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
