using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class S25AssignmentBuilder
{
    const string Root = "Assets/S25";
    [MenuItem("CG/S25/Build Assignment")]
    public static void BuildAll()
    {
        EnsureFolders();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        EnsureDecalRendererFeature();
        Material shield = CreateShieldMaterial("Assets/S24/Materials/Mat_S24_Shield.mat", 0.65f);
        CreateShieldScene(shield);
        GameObject decalPrefab = CreateDecalPrefab();
        CreateLandscapeScene(decalPrefab);
        File.WriteAllText(Path.Combine(Application.dataPath, "S25/S25_Reflection_Description.txt"),
            "Baked Reflection Probe는 Bake 시점에 수집한 정적 장면의 큐브맵만 저장하므로, Bake 뒤 움직이는 물체는 반사에 갱신되지 않는다.\n" +
            "이 장면의 Fire_Smoke는 시간에 따라 움직이는 파티클이므로 Baked Reflection Probe에 현재 연기 모양이 정확히 비치지 않는다.\n" +
            "또한 Probe는 한 위치에서 본 모습을 근사하므로, Probe 박스 밖에 있거나 시야가 크게 다른 물체의 반사는 왜곡될 수 있다.\n" +
            "따라서 연기까지 실시간으로 반영하려면 실시간 Probe를 사용하거나 장면을 다시 Bake해야 한다.");
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/S25/Scenes/S25_Landscape.unity", OpenSceneMode.Single);
        Debug.Log("S25 assignment scenes/assets created.");
    }

    [MenuItem("CG/S25/Bake Reflection Probe")]
    public static void BakeReflectionProbe()
    {
        const string path = "Assets/S25/Scenes/S25_Landscape.unity";
        if (!File.Exists(Path.Combine(Application.dataPath, "S25/Scenes/S25_Landscape.unity")))
        {
            Debug.LogWarning("S25_Landscape scene is missing. Build the assignment first.");
            return;
        }
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        Lightmapping.Bake();
        EditorSceneManager.SaveScene(scene, path);
        AssetDatabase.SaveAssets();
        Debug.Log("S25 reflection probe bake completed.");
    }

    static void EnsureDecalRendererFeature()
    {
        var data = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>("Assets/Settings/PC_Renderer.asset");
        if (data == null) return;
        foreach (var feature in data.rendererFeatures) if (feature is DecalRendererFeature) return;
        var decal = ScriptableObject.CreateInstance<DecalRendererFeature>();
        decal.name = "S25_DecalRendererFeature";
        AssetDatabase.AddObjectToAsset(decal, data);
        data.rendererFeatures.Add(decal);
        EditorUtility.SetDirty(data); AssetDatabase.SaveAssets();
    }

    static void EnsureFolders()
    {
        foreach (string path in new[] { "Assets/S24", "Assets/S24/Materials", "Assets/S25", "Assets/S25/Editor", "Assets/S25/Scripts", "Assets/S25/Shaders", "Assets/S25/Materials", "Assets/S25/Prefabs", "Assets/S25/Scenes" })
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parent = Path.GetDirectoryName(path).Replace('\\', '/');
                string name = Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, name);
            }
    }

    static Material CreateShieldMaterial(string path, float opacity)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("CG/S25/Shield");
        if (mat == null) { mat = new Material(shader != null ? shader : Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(mat, path); }
        if (shader != null) mat.shader = shader;
        mat.SetColor("_FresnelColor", new Color(0.08f, 0.55f, 1f, 1f));
        mat.SetColor("_WaterColor", new Color(0.04f, 0.25f, 0.9f, 1f));
        mat.SetColor("_ImpactColor", new Color(0.15f, 0.9f, 1f, 1f));
        mat.SetFloat("_BorderOpacity", 1f); mat.SetFloat("_Opacity", opacity); mat.SetFloat("_WaveSpeed", 1.5f); mat.SetFloat("_WaveWidth", 0.16f); mat.SetFloat("_RingFade", 1.6f); mat.SetVector("_FlowDirection", new Vector4(0.7f, 0.2f, 0, 0));
        EditorUtility.SetDirty(mat); AssetDatabase.SaveAssets();
        AssetDatabase.CopyAsset(path, "Assets/S25/Materials/Mat_S25_Shield.mat");
        return mat;
    }

    static void CreateShieldScene(Material baseMat)
    {
        NewScene("Assets/S25/Scenes/S25_Shield.unity");
        RenderSettings.ambientLight = new Color(0.025f, 0.035f, 0.08f);
        CreatePrimitive(PrimitiveType.Plane, "Shield_Floor", Vector3.zero, new Vector3(1.4f, 1, 1.4f), LitMat("ShieldFloor", new Color(0.025f, 0.04f, 0.08f), 0.1f, 0.6f));
        CreateShield("S24_OriginalShield", new Vector3(-2.6f, 1.55f, 0), baseMat, 0.65f);
        CreateShield("S24_MissionA_OpacityZero", new Vector3(0, 1.55f, 0), baseMat, 0f);
        CreateShield("S24_MissionB_FadeRing", new Vector3(2.6f, 1.55f, 0), baseMat, 0.65f);
        GameObject back = CreatePrimitive(PrimitiveType.Cube, "Shield_Backdrop", new Vector3(0, 2.2f, 2.6f), new Vector3(8, 4, 0.2f), LitMat("Backdrop", new Color(0.015f, 0.02f, 0.05f), 0, 0.4f));
        GameObject cam = new GameObject("S25_ShieldCamera"); cam.tag = "MainCamera"; cam.AddComponent<Camera>(); cam.transform.position = new Vector3(0, 2.1f, -8f); cam.transform.LookAt(new Vector3(0, 1.4f, 0)); cam.GetComponent<Camera>().fieldOfView = 42f;
        GameObject light = new GameObject("Shield_KeyLight"); light.AddComponent<Light>().type = LightType.Directional; light.transform.rotation = Quaternion.Euler(35, -25, 0); light.GetComponent<Light>().intensity = 1.2f; light.GetComponent<Light>().color = new Color(0.45f, 0.65f, 1f);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/S25/Scenes/S25_Shield.unity");
    }

    static void CreateShield(string name, Vector3 pos, Material baseMat, float opacity)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere); go.name = name; go.transform.position = pos; go.transform.localScale = Vector3.one * 2.2f; go.GetComponent<Renderer>().sharedMaterial = baseMat;
        go.GetComponent<Renderer>().sharedMaterial = Object.Instantiate(baseMat); go.GetComponent<Renderer>().sharedMaterial.name = "Mat_" + name; go.GetComponent<Renderer>().sharedMaterial.SetFloat("_Opacity", opacity);
        var click = go.AddComponent<Trigger_OnClickPoint>(); go.AddComponent<Actor_SetImpactProperty>();
    }

    static GameObject CreateDecalPrefab()
    {
        string path = "Assets/S25/Prefabs/Decal_Puddle.prefab";
        GameObject old = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (old != null) Object.DestroyImmediate(old);
        GameObject go = new GameObject("Decal_Puddle"); go.transform.localScale = Vector3.one;
        GameObject projectorObject = new GameObject("DecalProjector"); projectorObject.transform.SetParent(go.transform); projectorObject.transform.localRotation = Quaternion.Euler(90, 0, 0); projectorObject.transform.localPosition = Vector3.zero;
        var projector = projectorObject.AddComponent<DecalProjector>(); projector.size = new Vector3(1.1f, 0.6f, 1.1f); projector.pivot = new Vector3(0, 0, 0.3f); projector.material = null; projector.drawDistance = 60f;
        projectorObject.SetActive(false);
        GameObject surface = GameObject.CreatePrimitive(PrimitiveType.Cylinder); surface.name = "ReflectivePuddleSurface"; surface.transform.SetParent(go.transform); surface.transform.localPosition = new Vector3(0, 0.035f, 0); surface.transform.localRotation = Quaternion.identity; surface.transform.localScale = new Vector3(1.35f, 0.018f, 0.82f); surface.GetComponent<Renderer>().sharedMaterial = PuddleSurfaceMat(); Object.DestroyImmediate(surface.GetComponent<Collider>());
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path); Object.DestroyImmediate(go); return prefab;
    }

    static Material PuddleSurfaceMat()
    {
        string path = "Assets/S25/Materials/Mat_S25_PuddleSurface.mat"; Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (mat == null) { mat = new Material(shader != null ? shader : Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(mat, path); }
        if (shader != null) mat.shader = shader; if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(0.025f,0.28f,0.52f,1f)); if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic",0.65f); if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness",0.96f); EditorUtility.SetDirty(mat); return mat;
    }

    static Material DecalMat()
    {
        string path = "Assets/S25/Materials/Mat_S25_Puddle.mat"; Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); Shader shader = Shader.Find("Universal Render Pipeline/Decal");
        if (mat == null) { mat = new Material(shader != null ? shader : Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, path); }
        if (shader != null) mat.shader = shader; if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(0.015f, 0.11f, 0.22f, 0.78f)); if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.95f); if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.05f); EditorUtility.SetDirty(mat); return mat;
    }

    static void CreateLandscapeScene(GameObject decalPrefab)
    {
        string source = "Assets/S15/S15_Landscape.unity"; if (!File.Exists(Path.Combine(Application.dataPath, "S15/S15_Landscape.unity"))) NewScene("Assets/S25/Scenes/S25_Landscape.unity"); else EditorSceneManager.OpenScene(source, OpenSceneMode.Single);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/S25/Scenes/S25_Landscape.unity");
        ApplyTableFlowMaterial();
        GameObject ground = FindGround(); if (ground == null) ground = CreatePrimitive(PrimitiveType.Plane, "S25_Ground", Vector3.zero, new Vector3(6,1,6), LitMat("GroundFallback", new Color(0.08f,0.09f,0.1f), 0, 0.6f));
        GameObject decalRoot = GameObject.Find("S25_Decals"); if (decalRoot == null) decalRoot = new GameObject("S25_Decals"); decalRoot.transform.position = Vector3.zero; decalRoot.transform.localScale = Vector3.one;
        AddOrGet<Trigger_OnClickSurface>(ground); AddOrGet<Trigger_OnDragSurface>(ground); var actor = AddOrGet<Actor_SpawnDecal>(ground); actor.decalPrefab = decalPrefab; actor.parent = decalRoot.transform; actor.maxDecals = 64;
        GameObject deckInput = GameObject.Find("S25_DeckPuddleInput");
        if (deckInput == null)
        {
            deckInput = GameObject.CreatePrimitive(PrimitiveType.Plane);
            deckInput.name = "S25_DeckPuddleInput";
            deckInput.transform.position = new Vector3(0f, 0.02f, 1.15f);
            deckInput.transform.localScale = new Vector3(2.8f, 1f, 2.2f);
            var deckRenderer = deckInput.GetComponent<Renderer>();
            if (deckRenderer != null) deckRenderer.enabled = false;
            deckInput.transform.SetParent(decalRoot.transform, true);
        }
        AddOrGet<Trigger_OnClickSurface>(deckInput); AddOrGet<Trigger_OnDragSurface>(deckInput); var deckActor = AddOrGet<Actor_SpawnDecal>(deckInput); deckActor.decalPrefab = decalPrefab; deckActor.parent = decalRoot.transform; deckActor.maxDecals = 64;
        GameObject starterPuddle = Object.Instantiate(decalPrefab, new Vector3(0.85f, 0.06f, 1.05f), Quaternion.identity, decalRoot.transform); starterPuddle.name = "S25_DeckPuddle_Example"; starterPuddle.transform.localScale = Vector3.one * 1.1f;
        GameObject probeGo = GameObject.Find("S25_ReflectionProbe"); if (probeGo == null) probeGo = new GameObject("S25_ReflectionProbe"); probeGo.transform.position = new Vector3(0, 2.4f, 0); var probe = AddOrGet<ReflectionProbe>(probeGo); probe.mode = ReflectionProbeMode.Baked; probe.resolution = 256; probe.size = new Vector3(14, 7, 14); probe.boxProjection = true; probe.importance = 1; probe.refreshMode = ReflectionProbeRefreshMode.OnAwake; probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.AllFacesAtOnce; probe.renderDynamicObjects = true;
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/S25/Scenes/S25_Landscape.unity");
    }

    static void ApplyTableFlowMaterial()
    {
        string sourcePath = "Assets/S15/Materials/Mat_S15_SG_Flow.mat";
        string targetPath = "Assets/S25/Materials/Mat_S25_TableFlow.mat";
        if (!File.Exists(Path.Combine(Application.dataPath, "S25/Materials/Mat_S25_TableFlow.mat"))) AssetDatabase.CopyAsset(sourcePath, targetPath);
        Material flow = AssetDatabase.LoadAssetAtPath<Material>(targetPath);
        GameObject table = GameObject.Find("Table");
        if (table == null || flow == null) return;
        foreach (Renderer r in table.GetComponentsInChildren<Renderer>(true)) if (r.gameObject.name == "Cube" || r.gameObject.name == "Table") r.sharedMaterial = flow;
    }

    static GameObject FindGround()
    {
        foreach (Collider c in Object.FindObjectsOfType<Collider>()) if (c.gameObject.name.Equals("Ground", System.StringComparison.OrdinalIgnoreCase)) return c.gameObject;
        foreach (Collider c in Object.FindObjectsOfType<Collider>()) { string n=c.gameObject.name.ToLowerInvariant(); if (n.Contains("ground") || n.Contains("landscape") || n.Contains("terrain")) return c.gameObject; }
        return null;
    }
    static T AddOrGet<T>(GameObject go) where T : Component { T c=go.GetComponent<T>(); return c != null ? c : go.AddComponent<T>(); }
    static void NewScene(string dest) { EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), dest); }
    static GameObject CreatePrimitive(PrimitiveType type,string name,Vector3 pos,Vector3 scale,Material mat){GameObject go=GameObject.CreatePrimitive(type);go.name=name;go.transform.position=pos;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=mat;return go;}
    static Material LitMat(string name,Color color,float metallic,float smooth){Material m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.name=name;m.color=color;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metallic);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",smooth);return m;}
}
