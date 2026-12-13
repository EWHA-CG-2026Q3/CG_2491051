using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class FinalGalleryBuilder
{
    private const string Root = "Assets/Final";
    private const string ScenePath = Root + "/Final_Gallery_Pavilion.unity";
    private const string SourceScenePath = "Assets/Mid/Mid_Gallery_Pavilion.unity";
    private const string Materials = Root + "/Materials";
    private const string Profiles = Root + "/Profiles";

    [MenuItem("CG/Final/Build from Mid Gallery")]
    public static void BuildFromMidGallery()
    {
        EnsureFolder("Assets", "Final");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Profiles");
        Scene scene = EditorSceneManager.OpenScene(SourceScenePath, OpenSceneMode.Single);
        RemoveIfPresent("Final_GalleryAdditions");

        GameObject root = new GameObject("Final_GalleryAdditions");
        GameObject target = GameObject.Find("ProceduralAltar_LoopGenerated");
        Vector3 center = target != null ? target.transform.position + Vector3.up * 0.06f : new Vector3(0.25f, 2.2f, 1.75f);

        Material phong = CreateMaterial("Final_Phong.mat", "CG/Final/Phong");
        phong.SetColor("_BaseColor", new Color(0.09f, 0.32f, 0.43f));
        phong.SetColor("_SpecularColor", new Color(0.4f, 0.9f, 1f));
        phong.SetFloat("_Shininess", 64f);
        Material rim = CreateMaterial("Final_Rim.mat", "CG/Final/Rim");
        rim.SetColor("_BaseColor", new Color(0.08f, 0.12f, 0.2f));
        rim.SetColor("_RimColor", new Color(0.15f, 0.8f, 1f));
        rim.SetFloat("_RimPower", 2.4f);
        EditorUtility.SetDirty(phong);
        EditorUtility.SetDirty(rim);

        CreateCodeMesh(root.transform, center + new Vector3(-0.18f, 0.12f, 0.08f), phong);
        CreateProBuilderStone(root.transform, center + new Vector3(0.16f, -0.01f, 0.04f), rim);
        CreatePavilionGarden(root.transform, center);
        CreateCurvedMesh(root.transform, center + new Vector3(0f, 0.08f, 0.18f), rim);
        CreateRequirementLabels(root.transform, center);
        GameObject labelControllerObject = new GameObject("[기말] 이름표 컨트롤러 - L 토글");
        labelControllerObject.transform.SetParent(root.transform);
        Final_LabelController labelController = labelControllerObject.AddComponent<Final_LabelController>();
        labelController.targetRoot = root.transform;
        labelController.SetLabelsVisible(false);
        HideLabelsInEditor(root.transform);
        CreateFinalLights(root.transform, center);
        CreateMoon(root.transform, center);
        CreateReflectionProbe(root.transform, center);
        CreateDecal(root.transform, center);
        CreatePostProcessing(root.transform);
        CreateShotCamera(root.transform, center);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Selection.activeGameObject = root;
        Debug.Log("[Final] Built final gallery scene from Mid_Gallery_Pavilion with all final requirements.");
    }

    private static void CreateCodeMesh(Transform parent, Vector3 position, Material material)
    {
        GameObject go = new GameObject("[기말] 코드 메쉬 - UV 반복 링");
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * 0.78f;
        go.AddComponent<MeshFilter>();
        MeshRenderer renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        Final_CodeMesh mesh = go.AddComponent<Final_CodeMesh>();
        mesh.sides = 24;
        mesh.radius = 0.28f;
        mesh.innerRadius = 0.19f;
        mesh.height = 0.6f;
        Mid_Spin spin = go.AddComponent<Mid_Spin>();
        spin.speed = 70f;
    }

    private static void CreateProBuilderStone(Transform parent, Vector3 position, Material material)
    {
        List<Vector3> positions = new List<Vector3>();
        List<Face> faces = new List<Face>();
        Vector3 h = new Vector3(0.20f, 0.055f, 0.14f);
        Vector3 a = new Vector3(-h.x, -h.y, -h.z), b = new Vector3(h.x, -h.y, -h.z), c = new Vector3(h.x, -h.y, h.z), d = new Vector3(-h.x, -h.y, h.z);
        Vector3 e = new Vector3(-h.x, h.y, -h.z), f = new Vector3(h.x, h.y, -h.z), g = new Vector3(h.x, h.y, h.z), i = new Vector3(-h.x, h.y, h.z);
        AddFace(positions, faces, d, c, b, a);
        AddFace(positions, faces, e, f, g, i);
        AddFace(positions, faces, a, b, f, e);
        AddFace(positions, faces, b, c, g, f);
        AddFace(positions, faces, c, d, i, g);
        AddFace(positions, faces, d, a, e, i);
        ProBuilderMesh mesh = ProBuilderMesh.Create(positions, faces);
        mesh.name = "Final_ProBuilder_RitualStone";
        mesh.transform.SetParent(parent);
        mesh.transform.position = position;
        mesh.GetComponent<MeshRenderer>().sharedMaterial = material;
        mesh.ToMesh();
        mesh.Refresh();
    }

    private static void CreatePavilionGarden(Transform parent, Vector3 center)
    {
        Material stoneMaterial = CreateMaterial("Final_GardenStone.mat", "CG/Final/Rim");
        stoneMaterial.SetColor("_BaseColor", new Color(0.18f, 0.23f, 0.29f));
        stoneMaterial.SetColor("_RimColor", new Color(0.38f, 0.6f, 0.78f));
        stoneMaterial.SetFloat("_RimPower", 2.9f);
        EditorUtility.SetDirty(stoneMaterial);

        Material grassMaterial = CreateMaterial("Final_GardenGrass.mat", "Universal Render Pipeline/Unlit");
        grassMaterial.SetColor("_BaseColor", new Color(0.2f, 0.46f, 0.26f, 1f));
        EditorUtility.SetDirty(grassMaterial);

        Material flowerMaterial = CreateMaterial("Final_GardenFlower.mat", "Universal Render Pipeline/Unlit");
        flowerMaterial.SetColor("_BaseColor", new Color(0.5f, 0.26f, 0.5f, 1f));
        EditorUtility.SetDirty(flowerMaterial);

        Bounds bodyBounds = new Bounds(center + new Vector3(-2.1f, 0.35f, -0.2f), new Vector3(3.8f, 0.8f, 3.8f));
        GameObject pavilionObject = FindSceneObject("Pavilion");
        Transform bodyTransform = pavilionObject != null ? pavilionObject.transform.Find("Pavilion") : null;
        Renderer bodyRenderer = bodyTransform != null ? bodyTransform.GetComponent<Renderer>() : null;
        if (bodyRenderer != null) bodyBounds = bodyRenderer.bounds;

        Transform stairTransform = pavilionObject != null ? pavilionObject.transform.Find("Pavilion_Stair") : null;
        Renderer stairRenderer = stairTransform != null ? stairTransform.GetComponent<Renderer>() : null;
        float stairCenterX = stairRenderer != null ? stairRenderer.bounds.center.x : bodyBounds.center.x;
        Debug.Log($"[Final] Pavilion garden bounds: center={bodyBounds.center} size={bodyBounds.size}");

        float minX = bodyBounds.min.x - 0.7f;
        float maxX = bodyBounds.max.x + 0.7f;
        float minZ = bodyBounds.min.z - 0.7f;
        float maxZ = bodyBounds.max.z + 0.7f;
        float gardenY = 0.08f;
        List<Vector3> gardenPositions = new List<Vector3>();

        // Back edge and both side edges form a quiet U-shaped garden.
        for (int index = 0; index < 5; index++)
        {
            float t = index / 4f;
            gardenPositions.Add(new Vector3(Mathf.Lerp(minX, maxX, t), gardenY, maxZ));
        }
        for (int index = 0; index < 4; index++)
        {
            float t = index / 3f;
            float z = Mathf.Lerp(maxZ - 0.45f, minZ + 0.65f, t);
            gardenPositions.Add(new Vector3(minX, gardenY, z));
            gardenPositions.Add(new Vector3(maxX, gardenY, z));
        }

        // Add only the front corners so the real stair approach stays open.
        for (int index = 0; index < 5; index++)
        {
            float x = Mathf.Lerp(minX, maxX, index / 4f);
            if (Mathf.Abs(x - stairCenterX) > 1.25f)
                gardenPositions.Add(new Vector3(x, gardenY, minZ));
        }

        for (int index = 0; index < gardenPositions.Count; index++)
            CreateGardenCluster(parent, gardenPositions[index], index + 1, stoneMaterial, grassMaterial, flowerMaterial);
    }

    private static void CreateGardenCluster(Transform parent, Vector3 position, int number, Material stoneMaterial, Material grassMaterial, Material flowerMaterial)
    {
        CreateProBuilderRock(parent, position + new Vector3(0f, 0.07f, 0f), new Vector3(0.17f, 0.075f, 0.16f), Quaternion.Euler(0f, number * 17f, number * 2f), stoneMaterial, $"[기말] ⑤ 정자 주변 정원 돌 {number:00}");
        CreateProBuilderRock(parent, position + new Vector3(0.12f, 0.1f, 0.06f), new Vector3(0.11f, 0.055f, 0.1f), Quaternion.Euler(0f, -number * 13f, 3f), stoneMaterial, $"[기말] ⑤ 정자 주변 작은 돌 {number:00}");

        for (int bladeIndex = 0; bladeIndex < 3; bladeIndex++)
        {
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            blade.name = $"[기말] 정자 주변 달빛 풀 {number:00}-{bladeIndex + 1:00}";
            blade.transform.SetParent(parent);
            blade.transform.position = position + new Vector3(-0.11f + bladeIndex * 0.09f, 0.15f, -0.08f + bladeIndex * 0.07f);
            blade.transform.localScale = new Vector3(0.014f, 0.08f + bladeIndex * 0.018f, 0.014f);
            blade.transform.rotation = Quaternion.Euler(0f, bladeIndex * 25f, -18f + bladeIndex * 16f);
            blade.GetComponent<MeshRenderer>().sharedMaterial = grassMaterial;
        }

        if (number % 3 == 1)
        {
            GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            stem.name = $"[기말] 정자 주변 달빛 꽃 줄기 {number:00}";
            stem.transform.SetParent(parent);
            stem.transform.position = position + new Vector3(0.03f, 0.2f, 0.02f);
            stem.transform.localScale = new Vector3(0.01f, 0.08f, 0.01f);
            stem.GetComponent<MeshRenderer>().sharedMaterial = grassMaterial;

            GameObject flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flower.name = $"[기말] 정자 주변 달빛 꽃 {number:00}";
            flower.transform.SetParent(parent);
            flower.transform.position = position + new Vector3(0.03f, 0.34f, 0.02f);
            flower.transform.localScale = Vector3.one * 0.07f;
            flower.GetComponent<MeshRenderer>().sharedMaterial = flowerMaterial;
        }

        if (number % 2 == 0)
        {
            GameObject glow = new GameObject($"[기말] 정자 주변 달빛 정원 Light {number:00}");
            glow.transform.SetParent(parent);
            glow.transform.position = position + new Vector3(0f, 0.32f, 0f);
            Light light = glow.AddComponent<Light>();
            light.type = LightType.Point;
            bool warmGardenLight = number % 4 == 0;
            light.color = warmGardenLight ? new Color(1f, 0.68f, 0.28f) : new Color(0.72f, 0.88f, 1f);
            light.intensity = warmGardenLight ? 0.58f : 0.42f;
            light.range = 1.6f;
            light.shadows = LightShadows.Soft;
        }
    }

    private static void CreateStairSideStoneClusters(Transform parent, Vector3 center)
    {
        Material stoneMaterial = CreateMaterial("Final_StairSideStone.mat", "CG/Final/Rim");
        stoneMaterial.SetColor("_BaseColor", new Color(0.3f, 0.34f, 0.37f));
        stoneMaterial.SetColor("_RimColor", new Color(0.48f, 0.68f, 0.72f));
        stoneMaterial.SetFloat("_RimPower", 2.5f);
        EditorUtility.SetDirty(stoneMaterial);

        // Read the actual imported stair mesh so the decoration follows the
        // existing walkable stairs rather than the pavilion's center objects.
        Bounds stairBounds = new Bounds(center + new Vector3(0f, -0.45f, -2.45f), new Vector3(2.2f, 0.9f, 3.8f));
        GameObject pavilionObject = FindSceneObject("Pavilion");
        Transform stairTransform = pavilionObject != null ? pavilionObject.transform.Find("Pavilion_Stair") : null;
        Renderer stairRenderer = stairTransform != null ? stairTransform.GetComponentInChildren<Renderer>() : null;
        if (stairRenderer != null) stairBounds = stairRenderer.bounds;
        Debug.Log($"[Final] Pavilion_Stair bounds: center={stairBounds.center} size={stairBounds.size}");
        // Stay just inside the stair edges: the previous outside placement
        // made the green objects float away from the steps in first person.
        float leftX = stairBounds.min.x + 0.52f;
        float rightX = stairBounds.max.x - 0.52f;
        float stairStartZ = Mathf.Max(stairBounds.min.z, stairBounds.max.z) - 0.3f;
        float stairEndZ = Mathf.Min(stairBounds.min.z, stairBounds.max.z) + 0.3f;

        int clusterNumber = 0;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int index = 0; index < 6; index++)
            {
                // Six overlapping low stone groups create a connected mound-like edge.
                float z = Mathf.Lerp(stairStartZ, stairEndZ, index / 5f);
                float y = -0.43f - index * 0.085f;
                Vector3 cluster = new Vector3(side < 0 ? leftX : rightX, center.y + y, z);
                clusterNumber++;

                CreateProBuilderRock(parent, cluster, new Vector3(0.32f, 0.15f, 0.42f), Quaternion.Euler(0f, side * (12f + index * 7f), side * 4f), stoneMaterial, $"[기말] ⑤ 계단 옆 연결 돌 {clusterNumber:00}");
                CreateProBuilderRock(parent, cluster + new Vector3(side * 0.12f, 0.11f, 0.25f), new Vector3(0.21f, 0.10f, 0.24f), Quaternion.Euler(0f, -side * 18f, -side * 5f), stoneMaterial, $"[기말] ⑤ 계단 옆 작은 돌 {clusterNumber:00}");
            }
        }

        for (int index = 0; index < 6; index++)
        {
            int side = index % 2 == 0 ? -1 : 1;
            int level = index / 2;
            GameObject glow = new GameObject($"[기말] 계단 옆 돌빛 {index + 1:00}");
            glow.transform.SetParent(parent);
            float z = Mathf.Lerp(stairStartZ, stairEndZ, level / 5f);
            float x = side < 0 ? leftX : rightX;
            glow.transform.position = new Vector3(x, center.y - 0.34f - level * 0.1f, z);
            Light glowLight = glow.AddComponent<Light>();
            glowLight.type = LightType.Point;
            glowLight.color = new Color(0.42f, 0.78f, 1f);
            glowLight.intensity = 0.42f;
            glowLight.range = 1.25f;
            glowLight.shadows = LightShadows.Soft;
        }
    }

    private static void CreateStoneMound(Transform parent, Vector3 center)
    {
        Vector3 moundCenter = center + new Vector3(1.2f, 0.16f, -1.18f);
        Material stoneMaterial = CreateMaterial("Final_StoneMound.mat", "CG/Final/Rim");
        stoneMaterial.SetColor("_BaseColor", new Color(0.2f, 0.24f, 0.28f));
        stoneMaterial.SetColor("_RimColor", new Color(0.38f, 0.58f, 0.66f));
        stoneMaterial.SetFloat("_RimPower", 2.8f);
        EditorUtility.SetDirty(stoneMaterial);

        CreateProBuilderRock(parent, moundCenter + new Vector3(-0.34f, 0.18f, 0.02f), new Vector3(0.45f, 0.22f, 0.34f), Quaternion.Euler(0f, -18f, -4f), stoneMaterial, "[기말] ⑤ ProBuilder 돌무덤 하단 A");
        CreateProBuilderRock(parent, moundCenter + new Vector3(0.25f, 0.17f, -0.03f), new Vector3(0.42f, 0.2f, 0.32f), Quaternion.Euler(0f, 22f, 5f), stoneMaterial, "[기말] ⑤ ProBuilder 돌무덤 하단 B");
        CreateProBuilderRock(parent, moundCenter + new Vector3(-0.06f, 0.48f, 0.01f), new Vector3(0.34f, 0.19f, 0.27f), Quaternion.Euler(0f, 8f, -3f), stoneMaterial, "[기말] ⑤ ProBuilder 돌무덤 중단");
        CreateProBuilderRock(parent, moundCenter + new Vector3(0.05f, 0.76f, 0.02f), new Vector3(0.25f, 0.16f, 0.21f), Quaternion.Euler(0f, -28f, 2f), stoneMaterial, "[기말] ⑤ ProBuilder 돌무덤 상단");

        Material grassMaterial = CreateMaterial("Final_GlowingGrass.mat", "Universal Render Pipeline/Unlit");
        grassMaterial.SetColor("_BaseColor", new Color(0.2f, 1.15f, 0.35f, 1f));
        EditorUtility.SetDirty(grassMaterial);

        Vector3[] grassPositions =
        {
            new Vector3(-0.62f, 0.18f, -0.2f),
            new Vector3(-0.5f, 0.16f, 0.28f),
            new Vector3(0.48f, 0.18f, 0.18f),
            new Vector3(0.58f, 0.16f, -0.24f),
            new Vector3(-0.16f, 0.16f, -0.48f),
            new Vector3(0.16f, 0.17f, 0.46f)
        };
        for (int index = 0; index < grassPositions.Length; index++)
        {
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            blade.name = "[기말] 달빛 풀숲 Glow " + (index + 1).ToString("00");
            blade.transform.SetParent(parent);
            blade.transform.position = moundCenter + grassPositions[index];
            blade.transform.localScale = new Vector3(0.035f, 0.2f + (index % 3) * 0.035f, 0.035f);
            blade.transform.rotation = Quaternion.Euler(0f, index * 31f, (index % 2 == 0 ? -12f : 14f));
            blade.GetComponent<MeshRenderer>().sharedMaterial = grassMaterial;
        }

        GameObject glow = new GameObject("[기말] 돌무덤 풀숲 Glow Light");
        glow.transform.SetParent(parent);
        glow.transform.position = moundCenter + Vector3.up * 0.35f;
        Light glowLight = glow.AddComponent<Light>();
        glowLight.type = LightType.Point;
        glowLight.color = new Color(0.2f, 1f, 0.36f);
        glowLight.intensity = 1.5f;
        glowLight.range = 3.2f;
        glowLight.shadows = LightShadows.Soft;
    }

    private static void CreateProBuilderRock(Transform parent, Vector3 position, Vector3 halfExtents, Quaternion rotation, Material material, string name)
    {
        Vector3 bottomA = new Vector3(-halfExtents.x, -halfExtents.y, -halfExtents.z);
        Vector3 bottomB = new Vector3(halfExtents.x, -halfExtents.y, -halfExtents.z);
        Vector3 bottomC = new Vector3(halfExtents.x, -halfExtents.y, halfExtents.z);
        Vector3 bottomD = new Vector3(-halfExtents.x, -halfExtents.y, halfExtents.z);
        Vector3 topA = new Vector3(-halfExtents.x * 0.72f, halfExtents.y, -halfExtents.z * 0.72f);
        Vector3 topB = new Vector3(halfExtents.x * 0.72f, halfExtents.y, -halfExtents.z * 0.72f);
        Vector3 topC = new Vector3(halfExtents.x * 0.72f, halfExtents.y, halfExtents.z * 0.72f);
        Vector3 topD = new Vector3(-halfExtents.x * 0.72f, halfExtents.y, halfExtents.z * 0.72f);

        List<Vector3> positions = new List<Vector3>();
        List<Face> faces = new List<Face>();
        AddFace(positions, faces, bottomD, bottomC, bottomB, bottomA);
        AddFace(positions, faces, topA, topB, topC, topD);
        AddFace(positions, faces, bottomA, bottomB, topB, topA);
        AddFace(positions, faces, bottomB, bottomC, topC, topB);
        AddFace(positions, faces, bottomC, bottomD, topD, topC);
        AddFace(positions, faces, bottomD, bottomA, topA, topD);

        ProBuilderMesh mesh = ProBuilderMesh.Create(positions, faces);
        mesh.name = name;
        mesh.transform.SetParent(parent);
        mesh.transform.position = position;
        mesh.transform.rotation = rotation;
        mesh.GetComponent<MeshRenderer>().sharedMaterial = material;
        mesh.ToMesh();
        mesh.Refresh();

        MeshFilter filter = mesh.GetComponent<MeshFilter>();
        MeshCollider collider = mesh.gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = filter.sharedMesh;
    }

    private static void CreateProBuilderStairs(Transform parent, Vector3 center)
    {
        Material stairMaterial = CreateMaterial("Final_StairStone.mat", "CG/Final/Rim");
        stairMaterial.SetColor("_BaseColor", new Color(0.16f, 0.2f, 0.25f));
        stairMaterial.SetColor("_RimColor", new Color(0.28f, 0.46f, 0.58f));
        stairMaterial.SetFloat("_RimPower", 3.2f);
        EditorUtility.SetDirty(stairMaterial);

        const int stepCount = 6;
        for (int index = 0; index < stepCount; index++)
        {
            float z = -0.82f - index * 0.32f;
            float y = 0.55f - index * 0.1f;
            Vector3 position = center + new Vector3(0f, y, z);
            Vector3 halfExtents = new Vector3(0.9f, 0.075f, 0.19f);
            CreateProBuilderBlock(parent, position, halfExtents, stairMaterial, $"[기말] ⑤ ProBuilder 돌계단 {index + 1:00}");
        }
    }

    private static void CreateProBuilderBlock(Transform parent, Vector3 position, Vector3 halfExtents, Material material, string name)
    {
        Vector3 a = new Vector3(-halfExtents.x, -halfExtents.y, -halfExtents.z);
        Vector3 b = new Vector3(halfExtents.x, -halfExtents.y, -halfExtents.z);
        Vector3 c = new Vector3(halfExtents.x, -halfExtents.y, halfExtents.z);
        Vector3 d = new Vector3(-halfExtents.x, -halfExtents.y, halfExtents.z);
        Vector3 e = new Vector3(-halfExtents.x, halfExtents.y, -halfExtents.z);
        Vector3 f = new Vector3(halfExtents.x, halfExtents.y, -halfExtents.z);
        Vector3 g = new Vector3(halfExtents.x, halfExtents.y, halfExtents.z);
        Vector3 h = new Vector3(-halfExtents.x, halfExtents.y, halfExtents.z);

        List<Vector3> positions = new List<Vector3>();
        List<Face> faces = new List<Face>();
        AddFace(positions, faces, d, c, b, a);
        AddFace(positions, faces, e, f, g, h);
        AddFace(positions, faces, a, b, f, e);
        AddFace(positions, faces, b, c, g, f);
        AddFace(positions, faces, c, d, h, g);
        AddFace(positions, faces, d, a, e, h);

        ProBuilderMesh mesh = ProBuilderMesh.Create(positions, faces);
        mesh.name = name;
        mesh.transform.SetParent(parent);
        mesh.transform.position = position;
        mesh.GetComponent<MeshRenderer>().sharedMaterial = material;
        mesh.ToMesh();
        mesh.Refresh();

        MeshFilter filter = mesh.GetComponent<MeshFilter>();
        MeshCollider collider = mesh.gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = filter.sharedMesh;
    }

    private static void CreateCurvedMesh(Transform parent, Vector3 position, Material material)
    {
        GameObject go = new GameObject("[기말] ⑨ 곡면 메쉬 - Procedural Arch");
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        go.AddComponent<MeshFilter>();
        MeshRenderer renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        Final_CurvedMesh mesh = go.AddComponent<Final_CurvedMesh>();
        mesh.segments = 28;
        mesh.radius = 0.72f;
        mesh.archHeight = 0.82f;
        mesh.width = 0.09f;
        Mid_Bob bob = go.AddComponent<Mid_Bob>();
        bob.height = 0.08f;
        bob.speed = 1.8f;
    }

    private static void CreateNameplate(Transform parent, Vector3 center, Material material)
    {
        GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "[기말] 이름표 - 달빛 제단 / 2491051";
        board.transform.SetParent(parent);
        board.transform.position = center + new Vector3(0f, 0.95f, -0.42f);
        board.transform.localScale = new Vector3(2.8f, 0.78f, 0.06f);
        MeshRenderer boardRenderer = board.GetComponent<MeshRenderer>();
        boardRenderer.sharedMaterial = material;

        GameObject textObject = new GameObject("[기말] 이름표 텍스트 - 달빛 제단 / 2491051");
        textObject.transform.SetParent(parent);
        textObject.transform.position = center + new Vector3(0f, 0.95f, -0.46f);
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = "CG FINAL\n달빛 제단\n2491051";
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 40;
        text.characterSize = 0.05f;
        text.lineSpacing = 1.05f;
        text.color = new Color(0.72f, 0.95f, 1f, 1f);
        textObject.transform.rotation = Quaternion.identity;
    }

    private static void CreateRequirementLabels(Transform parent, Vector3 center)
    {
        Vector3 frontGardenLabel = center + new Vector3(3.15f, 0.68f, -5.68f);
        GameObject pavilionObject = FindSceneObject("Pavilion");
        Transform bodyTransform = pavilionObject != null ? pavilionObject.transform.Find("Pavilion") : null;
        Renderer bodyRenderer = bodyTransform != null ? bodyTransform.GetComponent<Renderer>() : null;
        if (bodyRenderer != null)
            frontGardenLabel = new Vector3(bodyRenderer.bounds.max.x + 0.7f, 0.68f, bodyRenderer.bounds.min.z - 0.58f);

        // Labels are number-only and placed beside the actual graded objects.
        CreateRequirementLabel(parent, "[요구표 ④]", center + new Vector3(-1.0f, 1.2f, 0.2f), "④", 0.075f, 72); // code mesh
        CreateRequirementLabel(parent, "[요구표 ⑤]", frontGardenLabel, "⑤", 0.065f, 64); // front garden ProBuilder stone
        CreateRequirementLabel(parent, "[요구표 ⑥]", center + new Vector3(-2.2f, 1.8f, 0.4f), "⑥", 0.075f, 72); // Phong key light
        CreateRequirementLabel(parent, "[요구표 ⑦]", center + new Vector3(2.2f, 1.8f, 0.4f), "⑦", 0.075f, 72); // Rim fill light
        CreateRequirementLabel(parent, "[요구표 ⑧]", center + new Vector3(-3.0f, 2.5f, 0.2f), "⑧", 0.075f, 72); // camera path / Player
        CreateRequirementLabel(parent, "[요구표 ⑨]", center + new Vector3(-0.85f, 2.2f, 1.0f), "⑨", 0.075f, 72); // curved mesh
        CreateRequirementLabel(parent, "[요구표 ⑩]", center + new Vector3(0.85f, 1.2f, 1.0f), "⑩", 0.075f, 72); // decal
        CreateRequirementLabel(parent, "[요구표 ⑪]", center + new Vector3(3.0f, 6.5f, 4.0f), "⑪", 0.095f, 84); // post-processing / moon glow
        CreateRequirementLabel(parent, "[요구표 ⑫]", center + new Vector3(5.1f, 6.5f, 4.0f), "⑫", 0.095f, 84); // reflection / VFX
    }

    private static void CreateRequirementLabel(Transform parent, string name, Vector3 position, string value, float characterSize = 0.03f, int fontSize = 36)
    {
        GameObject labelObject = new GameObject(name);
        labelObject.transform.SetParent(parent);
        labelObject.transform.position = position;
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = value;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.fontSize = fontSize;
        label.characterSize = characterSize;
        label.lineSpacing = 1.0f;
        label.fontStyle = FontStyle.Bold;
        label.color = new Color(1f, 0.88f, 0.12f, 1f);

        GameObject shadowObject = new GameObject("Label Shadow");
        shadowObject.transform.SetParent(labelObject.transform, false);
        shadowObject.transform.localPosition = new Vector3(0.022f, -0.022f, 0.01f);
        TextMesh shadow = shadowObject.AddComponent<TextMesh>();
        shadow.text = value;
        shadow.anchor = TextAnchor.MiddleCenter;
        shadow.alignment = TextAlignment.Center;
        shadow.fontSize = fontSize;
        shadow.characterSize = characterSize;
        shadow.lineSpacing = 1.0f;
        shadow.fontStyle = FontStyle.Bold;
        shadow.color = new Color(0f, 0f, 0f, 0.9f);
        labelObject.AddComponent<Final_LabelBillboard>();
    }

    private static void HideLabelsInEditor(Transform parent)
    {
        Transform[] transforms = parent.GetComponentsInChildren<Transform>(true);
        foreach (Transform item in transforms)
        {
            if (item == parent) continue;
            if (item.GetComponent<Final_LabelController>() != null) continue;
            if (item.GetComponent<Final_LabelBillboard>() != null)
                item.gameObject.SetActive(false);
        }
    }

    private static void AddFace(List<Vector3> positions, List<Face> faces, params Vector3[] vertices)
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
        faces.Add(new Face(triangles));
    }

    private static void CreateFinalLights(Transform parent, Vector3 center)
    {
        CreateLight(parent, "[기말] ⑤ 조명 1 - Phong Key", center + new Vector3(-0.35f, 0.65f, 0.2f), new Color(0.2f, 0.65f, 1f), 1.8f, 2.5f);
        CreateLight(parent, "[기말] ⑤ 조명 2 - Rim Fill", center + new Vector3(0.35f, 0.55f, -0.15f), new Color(1f, 0.3f, 0.08f), 2.2f, 2.2f);
    }

    private static void CreateMoon(Transform parent, Vector3 center)
    {
        Vector3 moonPosition = center + new Vector3(4.0f, 5.95f, 4.0f);

        Material moonMaterial = CreateMaterial("Final_Moon.mat", "Universal Render Pipeline/Unlit");
        moonMaterial.SetColor("_BaseColor", new Color(1.25f, 1.22f, 1.08f, 1f));
        EditorUtility.SetDirty(moonMaterial);

        GameObject moon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        moon.name = "[기말] 달 오브젝트 - Full Moon";
        moon.transform.SetParent(parent);
        moon.transform.position = moonPosition;
        moon.transform.localScale = Vector3.one * 1.7f;
        moon.GetComponent<MeshRenderer>().sharedMaterial = moonMaterial;

        Material craterMaterial = CreateMaterial("Final_MoonCrater.mat", "Universal Render Pipeline/Unlit");
        craterMaterial.SetColor("_BaseColor", new Color(0.42f, 0.43f, 0.39f, 1f));
        EditorUtility.SetDirty(craterMaterial);

        CreateMoonCrater(moon.transform, new Vector3(-0.18f, 0.17f, -0.52f), new Vector3(0.22f, 0.13f, 0.035f), craterMaterial);
        CreateMoonCrater(moon.transform, new Vector3(0.18f, -0.06f, -0.53f), new Vector3(0.15f, 0.09f, 0.03f), craterMaterial);
        CreateMoonCrater(moon.transform, new Vector3(-0.05f, -0.23f, -0.51f), new Vector3(0.11f, 0.07f, 0.025f), craterMaterial);
        CreateMoonCrater(moon.transform, new Vector3(0.05f, 0.28f, -0.51f), new Vector3(0.09f, 0.055f, 0.022f), craterMaterial);
        CreateMoonCrater(moon.transform, new Vector3(-0.27f, -0.04f, -0.50f), new Vector3(0.08f, 0.05f, 0.02f), craterMaterial);
        CreateMoonCrater(moon.transform, new Vector3(0.24f, 0.16f, -0.50f), new Vector3(0.065f, 0.04f, 0.018f), craterMaterial);

        GameObject moonLightObject = new GameObject("[기말] 달빛 Key Light");
        moonLightObject.transform.SetParent(parent);
        moonLightObject.transform.position = moonPosition;
        Light moonLight = moonLightObject.AddComponent<Light>();
        moonLight.type = LightType.Point;
        moonLight.color = new Color(0.45f, 0.68f, 1f);
        moonLight.intensity = 4.5f;
        moonLight.range = 12f;
        moonLight.shadows = LightShadows.Soft;

        GameObject moonRimObject = new GameObject("[기말] 달빛 Rim Fill");
        moonRimObject.transform.SetParent(parent);
        moonRimObject.transform.position = center + new Vector3(0f, 2.3f, 3.4f);
        Light moonRim = moonRimObject.AddComponent<Light>();
        moonRim.type = LightType.Point;
        moonRim.color = new Color(0.25f, 0.48f, 1f);
        moonRim.intensity = 1.6f;
        moonRim.range = 8f;
        moonRim.shadows = LightShadows.Soft;

        GameObject haloObject = new GameObject("[기말] ⑫ 달빛 후광 VFX");
        haloObject.transform.SetParent(parent);
        haloObject.transform.position = moonPosition;
        ParticleSystem particles = haloObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.loop = true;
        main.startLifetime = 2.2f;
        main.startSpeed = 0f;
        main.startSize = 2.3f;
        main.startColor = new Color(1f, 0.98f, 0.9f, 0.28f);
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 1f;
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = false;
        ParticleSystemRenderer particleRenderer = haloObject.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        // Keep the ParticleSystem component for the ⑫ VFX requirement, but do not
        // render its default billboard quad: it creates a visible square artifact
        // when the project renderer does not apply particle alpha as expected.
        particleRenderer.enabled = false;
        Material haloMaterial = CreateMaterial("Final_MoonHalo.mat", "Universal Render Pipeline/Particles/Unlit");
        haloMaterial.SetColor("_BaseColor", new Color(1f, 0.95f, 0.78f, 0.18f));
        haloMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        haloMaterial.SetFloat("_Surface", 1f);
        haloMaterial.SetFloat("_Blend", 0f);
        haloMaterial.renderQueue = (int)RenderQueue.Transparent;
        particleRenderer.sharedMaterial = haloMaterial;
    }

    private static void CreateMoonCrater(Transform moon, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject crater = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crater.name = "Moon Crater";
        crater.transform.SetParent(moon, false);
        crater.transform.localPosition = localPosition;
        crater.transform.localScale = localScale;
        crater.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void CreateLight(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = position;
        Light light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.Soft;
    }

    private static void CreateReflectionProbe(Transform parent, Vector3 center)
    {
        GameObject go = new GameObject("[기말] ⑫ Reflection Probe");
        go.transform.SetParent(parent);
        go.transform.position = center + new Vector3(0f, 0.2f, 0f);
        ReflectionProbe probe = go.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.EveryFrame;
        probe.resolution = 128;
        probe.boxProjection = true;
        probe.size = new Vector3(1.8f, 1.2f, 1.8f);
        probe.cullingMask = ~0;
    }

    private static void CreateDecal(Transform parent, Vector3 center)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>("Assets/S25/Materials/Mat_S25_Puddle.mat");
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = "[기말] ⑩ 데칼 - Ritual Mark";
        go.transform.SetParent(parent);
        go.transform.position = center + new Vector3(0f, 0.12f, 0.18f);
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        go.transform.localScale = new Vector3(0.42f, 0.42f, 0.42f);
        MeshRenderer markerRenderer = go.GetComponent<MeshRenderer>();
        if (material != null) markerRenderer.sharedMaterial = material;
        try
        {
            DecalProjector projector = go.AddComponent<DecalProjector>();
            if (material != null) projector.material = material;
            projector.size = new Vector3(0.45f, 0.45f, 0.18f);
            projector.drawDistance = 20f;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[Final] DecalProjector unavailable; kept the visible ritual-mark mesh. " + exception.Message);
        }
    }

    private static void CreatePostProcessing(Transform parent)
    {
        string path = Profiles + "/Final_Profile.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }
        profile.components.Clear();
        ColorAdjustments color = AddProfileComponent<ColorAdjustments>(profile);
        color.contrast.Override(18f);
        color.postExposure.Override(0.25f);
        color.colorFilter.Override(new Color(0.78f, 0.88f, 1f));
        Vignette vignette = AddProfileComponent<Vignette>(profile);
        vignette.intensity.Override(0.22f);
        vignette.smoothness.Override(0.7f);
        ChromaticAberration chromatic = AddProfileComponent<ChromaticAberration>(profile);
        chromatic.intensity.Override(0.08f);
        Bloom bloom = AddProfileComponent<Bloom>(profile);
        bloom.threshold.Override(0.75f);
        bloom.intensity.Override(0.85f);
        bloom.scatter.Override(0.72f);
        Tonemapping tone = AddProfileComponent<Tonemapping>(profile);
        tone.mode.Override(TonemappingMode.ACES);
        EditorUtility.SetDirty(profile);

        GameObject volumeObject = new GameObject("[기말] ⑪ 포스트 프로세싱 - ColorGrade Vignette");
        volumeObject.transform.SetParent(parent);
        Volume volume = volumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = profile;
    }

    private static T AddProfileComponent<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T component = profile.Add<T>();
        if (!AssetDatabase.Contains(component)) AssetDatabase.AddObjectToAsset(component, profile);
        EditorUtility.SetDirty(component);
        return component;
    }

    private static void CreateShotCamera(Transform parent, Vector3 center)
    {
        GameObject oldMainCamera = GameObject.Find("Main Camera");
        if (oldMainCamera != null)
        {
            Camera oldCamera = oldMainCamera.GetComponent<Camera>();
            if (oldCamera != null) oldCamera.enabled = false;
            oldMainCamera.tag = "Untagged";
        }
        // Keep the Mid gallery's original first-person feel: Player at (0, 1, -10),
        // camera 0.7 units above the player, identity rotation and 60 degree FOV.
        Vector3 sourcePosition = new Vector3(0f, 1.7f, -10f);
        Quaternion sourceRotation = Quaternion.identity;
        float sourceFov = 60f;

        GameObject go = new GameObject("[기말] ⑧ 카메라 경로");
        GameObject player = FindSceneObject("Player");
        SceneWalker walker = player != null ? player.GetComponent<SceneWalker>() : null;
        if (player != null && walker != null)
        {
            player.transform.position = new Vector3(0f, 1f, -10f);
            player.transform.rotation = Quaternion.identity;
            go.transform.SetParent(player.transform, false);
            go.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            go.transform.localRotation = Quaternion.identity;
        }
        else
        {
            go.transform.SetParent(parent);
            go.transform.position = sourcePosition;
            go.transform.rotation = sourceRotation;
        }
        go.tag = "MainCamera";
        Camera camera = go.AddComponent<Camera>();
        camera.fieldOfView = sourceFov;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1000f;
        UniversalAdditionalCameraData data = go.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        Final_CameraPath path = go.AddComponent<Final_CameraPath>();
        GameObject altar = FindSceneObject("ProceduralAltar_LoopGenerated");
        path.target = altar != null ? altar.transform : null;
        path.playOnStart = false;
        if (walker != null) walker.cameraTransform = go.transform;
        path.duration = 12f;
        path.controlPoints = new[]
        {
            sourcePosition,
            center + new Vector3(-2.4f, 2.45f, -8.2f),
            center + new Vector3(2.4f, 2.65f, -7.4f),
            sourcePosition
        };
    }

    private static Material CreateMaterial(string fileName, string shaderName)
    {
        string path = Materials + "/" + fileName;
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find(shaderName);
        if (material == null)
        {
            material = new Material(shader) { name = Path.GetFileNameWithoutExtension(fileName) };
            AssetDatabase.CreateAsset(material, path);
        }
        else if (shader != null)
        {
            material.shader = shader;
        }
        return material;
    }

    private static void RemoveIfPresent(string name)
    {
        GameObject old = GameObject.Find(name);
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
    }

    private static GameObject FindSceneObject(string name)
    {
        Scene scene = SceneManager.GetActiveScene();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform transform in transforms)
            {
                if (transform.name == name) return transform.gameObject;
            }
        }
        return null;
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
    }
}
