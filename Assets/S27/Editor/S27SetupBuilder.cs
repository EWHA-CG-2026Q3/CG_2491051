using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.SceneManagement;

public static class S27SetupBuilder
{
    private const string Root = "Assets/S27";
    private const string VfxFolder = Root + "/VisualEffects";
    private const string SceneFolder = Root + "/Scenes";
    private const string ScenePath = SceneFolder + "/S27_Landscape.unity";
    private const string DustPath = VfxFolder + "/S27_Dust.vfx";
    private const string FireflyPath = VfxFolder + "/S27_Firefly.vfx";

    [MenuItem("CG/S27/Prepare Assignment (no capture)")]
    public static void PrepareAssignment()
    {
        EnsureFolders();
        CopyVfx("Packages/com.unity.visualeffectgraph/Samples~/VFXGraphAdditions/VFX/Smoke.vfx", DustPath);
        CopyVfx("Packages/com.unity.visualeffectgraph/Samples~/VFXGraphAdditions/VFX/Sparks.vfx", FireflyPath);
        TuneLectureDefaults(DustPath, FireflyPath);
        AssetDatabase.Refresh();

        Scene scene = EditorSceneManager.OpenScene("Assets/S26/S26_Landscape.unity", OpenSceneMode.Single);
        RestorePlayerCamera();
        RemoveIfPresent("S27_Dust");
        RemoveIfPresent("S27_Firefly");

        VisualEffectAsset dustAsset = AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(DustPath);
        VisualEffectAsset fireflyAsset = AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(FireflyPath);
        if (dustAsset == null || fireflyAsset == null)
            throw new System.InvalidOperationException("S27 VFX assets could not be loaded.");

        GameObject dust = CreateEffect("S27_Dust", dustAsset, Vector3.zero, Vector3.one);
        GameObject firefly = CreateEffect("S27_Firefly", fireflyAsset, Vector3.zero, Vector3.one);

        // Keep the S26 camera and the pavilion scene as the visual base, while
        // adding both VFX systems in the camera's view.
        dust.transform.SetSiblingIndex(0);
        firefly.transform.SetSiblingIndex(1);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = firefly;
        Debug.Log("[S27] Setup complete. Dust and Firefly are ready; no video or screenshot was created.");
    }

    private static void RestorePlayerCamera()
    {
        GameObject player = GameObject.Find("Player");
        GameObject cameraObject = GameObject.Find("Main Camera");
        if (player == null || cameraObject == null)
            return;

        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        cameraObject.transform.localRotation = Quaternion.Euler(35f, 0f, 0f);
        SceneWalker walker = player.GetComponent<SceneWalker>();
        if (walker != null)
            walker.cameraTransform = cameraObject.transform;
    }

    private static void TuneLectureDefaults(string dustPath, string fireflyPath)
    {
        string dustFile = Path.GetFullPath(Path.Combine(Application.dataPath, "..", dustPath));
        string dust = File.ReadAllText(dustFile);
        dust = ReplaceProperty(dust, "Spawn Rate", "4", "20");
        dust = ReplaceProperty(dust, "Bounds_center", "{\"x\":0.0,\"y\":1.0,\"z\":0.0}", "{\"x\":0.0,\"y\":1.5,\"z\":0.0}");
        dust = ReplaceProperty(dust, "Bounds_size", "{\"x\":2.0,\"y\":3.0,\"z\":2.0}", "{\"x\":3.5,\"y\":4.0,\"z\":3.5}");
        dust = ReplaceProperty(dust, "LifeTime", "3", "10");
        dust = ReplaceProperty(dust, "Initial Velocity_vector", "{\"x\":0.0,\"y\":0.5,\"z\":0.0}", "{\"x\":0.0,\"y\":0.01,\"z\":0.0}");
        dust = ReplaceProperty(dust, "Initial Velocity Divergence", "0.1", "0.02");
        dust = ReplaceProperty(dust, "Global Force_vector", "{\"x\":0.4000000059604645,\"y\":0.0,\"z\":0.0}", "{\"x\":0.0,\"y\":0.0,\"z\":0.0}");
        dust = ReplaceProperty(dust, "Drag", "1", "0.5");
        File.WriteAllText(dustFile, dust);

        string fireflyFile = Path.GetFullPath(Path.Combine(Application.dataPath, "..", fireflyPath));
        string firefly = File.ReadAllText(fireflyFile);
        firefly = ReplaceProperty(firefly, "Spawn Rate", "10", "0.5");
        firefly = ReplaceProperty(firefly, "Bounds_center", "{\"x\":0.0,\"y\":1.0,\"z\":0.0}", "{\"x\":0.0,\"y\":1.5,\"z\":0.0}");
        firefly = ReplaceProperty(firefly, "Bounds_size", "{\"x\":2.0,\"y\":3.0,\"z\":2.0}", "{\"x\":3.5,\"y\":4.0,\"z\":3.5}");
        firefly = ReplaceProperty(firefly, "Lifetime Min/Max", "{\"x\":0.5,\"y\":2.0}", "{\"x\":4.0,\"y\":6.0}");
        firefly = ReplaceProperty(firefly, "Size Min/Max", "{\"x\":0.009999999776482582,\"y\":0.03999999910593033}", "{\"x\":0.03,\"y\":0.05}");
        firefly = ReplaceProperty(firefly, "Turbulence Intensity", "0.02", "0.6");
        firefly = ReplaceProperty(firefly, "Color Over Life", "{\"colorKeys\":[{\"color\":{\"r\":21.11212730407715,\"g\":21.11212730407715,\"b\":21.11212730407715,\"a\":1.0},\"time\":0.1726405769586563},{\"color\":{\"r\":1.0,\"g\":1.0,\"b\":1.0,\"a\":1.0},\"time\":0.4092012047767633},{\"color\":{\"r\":1.0,\"g\":0.0,\"b\":0.0,\"a\":1.0},\"time\":1.0}],\"alphaKeys\":[{\"alpha\":0.0,\"time\":0.0},{\"alpha\":1.0,\"time\":0.09117265790700913},{\"alpha\":0.9577465055580139,\"time\":0.7764706015586853},{\"alpha\":0.0,\"time\":1.0}],\"gradientMode\":0}", "{\"colorKeys\":[{\"color\":{\"r\":0.0,\"g\":2.0,\"b\":0.0,\"a\":1.0},\"time\":0.0},{\"color\":{\"r\":0.4,\"g\":4.0,\"b\":0.05,\"a\":1.0},\"time\":0.5},{\"color\":{\"r\":2.0,\"g\":1.0,\"b\":0.0,\"a\":1.0},\"time\":1.0}],\"alphaKeys\":[{\"alpha\":0.0,\"time\":0.0},{\"alpha\":1.0,\"time\":0.15},{\"alpha\":1.0,\"time\":0.8},{\"alpha\":0.0,\"time\":1.0}],\"gradientMode\":0}");
        firefly = Regex.Replace(firefly, "(?m)^  blendMode: 0$", "  blendMode: 1");
        File.WriteAllText(fireflyFile, firefly);
        AssetDatabase.ImportAsset(dustPath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(fireflyPath, ImportAssetOptions.ForceUpdate);
    }

    private static string ReplaceProperty(string text, string propertyName, string oldValue, string newValue)
    {
        string pattern = "(name: " + Regex.Escape(propertyName) + ".*?m_SerializableObject: )" + Regex.Escape(oldValue);
        return Regex.Replace(text, pattern, "$1" + newValue, RegexOptions.Singleline);
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "S27");
        EnsureFolder(Root, "VisualEffects");
        EnsureFolder(Root, "Scenes");
        EnsureFolder(Root, "Editor");
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, name);
    }

    private static void CopyVfx(string source, string destination)
    {
        if (AssetDatabase.LoadAssetAtPath<Object>(destination) != null)
            AssetDatabase.DeleteAsset(destination);

        string packageRelative = source.Replace("Packages/com.unity.visualeffectgraph/", string.Empty);
        string[] packageDirs = Directory.GetDirectories(Path.Combine(Application.dataPath, "..", "Library", "PackageCache"), "com.unity.visualeffectgraph@*");
        if (packageDirs.Length == 0)
            throw new System.InvalidOperationException("Visual Effect Graph package cache was not found.");

        string sourceFile = Path.Combine(packageDirs[0], packageRelative.Replace('/', Path.DirectorySeparatorChar));
        string destinationFile = Path.GetFullPath(Path.Combine(Application.dataPath, "..", destination));
        Directory.CreateDirectory(Path.GetDirectoryName(destinationFile));
        File.Copy(sourceFile, destinationFile, true);
        AssetDatabase.ImportAsset(destination, ImportAssetOptions.ForceUpdate);
    }

    private static GameObject CreateEffect(string name, VisualEffectAsset asset, Vector3 position, Vector3 scale)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = scale;
        VisualEffect effect = go.AddComponent<VisualEffect>();
        effect.visualEffectAsset = asset;
        return go;
    }

    private static void RemoveIfPresent(string name)
    {
        GameObject old = GameObject.Find(name);
        if (old != null)
            Object.DestroyImmediate(old);
    }
}
