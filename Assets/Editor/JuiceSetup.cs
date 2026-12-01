using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Tools > Juice Pass: builds the effect prefabs, the post-processing profile
// and puts a Global Volume into every scene. Run once; then tune by hand in the Inspector.
public static class JuiceSetup
{
    const string FxDir = "Assets/Art/FX";
    const string PrefabDir = "Assets/Prefabs/FX";
    const string LibPath = "Assets/Resources/JuiceLibrary.asset";
    const string ProfilePath = "Assets/Settings/JuicePostFX.asset";
    const string FlashShaderName = "Shader Graphs/HitFlash";

    [MenuItem("Tools/Juice Pass/Set Up Everything")]
    public static void SetUpEverything()
    {
        CreateEffects();
        CreateVolumeProfile();
        SetUpScenes();
        ApplyHitFlashMaterial();
        Debug.Log("Juice Pass: done. Check Assets/Prefabs/FX, Assets/Settings/JuicePostFX and the Juice Volume in each scene.");
    }

    // ---------- 1. Particles ----------

    [MenuItem("Tools/Juice Pass/1. Create Effect Prefabs")]
    public static void CreateEffects()
    {
        Directory.CreateDirectory(FxDir);
        Directory.CreateDirectory(PrefabDir);
        Directory.CreateDirectory("Assets/Resources");

        Texture2D dot = CreateSoftDot();
        Material add = CreateParticleMaterial("FX_Additive", dot, true);
        Material alpha = CreateParticleMaterial("FX_Alpha", dot, false);

        var lib = AssetDatabase.LoadAssetAtPath<JuiceLibrary>(LibPath);
        if (lib == null)
        {
            lib = ScriptableObject.CreateInstance<JuiceLibrary>();
            AssetDatabase.CreateAsset(lib, LibPath);
        }

        Color yellow = new Color(1f, 0.85f, 0.3f), orange = new Color(1f, 0.45f, 0.1f);

        // Hit: a short yellow-orange spark burst, all around the contact point
        lib.hit = Build("FX_Hit", add, new Fx {
            count = 16, life = new Vector2(0.15f, 0.35f), speed = new Vector2(4f, 8f),
            size = new Vector2(0.08f, 0.18f), colA = yellow, colB = orange, stretch = true });

        // Boss defeated: the biggest burst in the game
        lib.bossDeath = Build("FX_BossDeath", add, new Fx {
            count = 40, secondBurst = 20, duration = 1f, life = new Vector2(0.4f, 0.8f), speed = new Vector2(5f, 12f),
            size = new Vector2(0.12f, 0.3f), colA = Color.white, colB = orange, stretch = true, maxParticles = 80, gravity = 0.4f });

        // Player hurt: red, medium
        lib.playerHurt = Build("FX_PlayerHurt", add, new Fx {
            count = 14, life = new Vector2(0.2f, 0.4f), speed = new Vector2(3f, 6f),
            size = new Vector2(0.08f, 0.18f), colA = new Color(1f, 0.3f, 0.25f), colB = new Color(0.7f, 0f, 0.05f) });

        // Player death: pieces that fall with gravity
        lib.playerDeath = Build("FX_PlayerDeath", add, new Fx {
            count = 30, duration = 0.8f, life = new Vector2(0.4f, 0.8f), speed = new Vector2(3f, 8f),
            size = new Vector2(0.1f, 0.25f), colA = Color.white, colB = new Color(1f, 0.3f, 0.25f), gravity = 1.5f, maxParticles = 50 });

        // Coin: small gold ring. Small event, small effect
        lib.coin = Build("FX_Coin", add, new Fx {
            count = 10, life = new Vector2(0.25f, 0.45f), speed = new Vector2(1.5f, 3f),
            size = new Vector2(0.06f, 0.14f), colA = new Color(1f, 0.95f, 0.5f), colB = new Color(1f, 0.75f, 0.1f) });

        // Heart: green "plus" sparkles that rise
        lib.heart = Build("FX_Heart", add, new Fx {
            count = 12, life = new Vector2(0.3f, 0.5f), speed = new Vector2(1f, 2.5f),
            size = new Vector2(0.08f, 0.16f), colA = new Color(0.5f, 1f, 0.55f), colB = new Color(1f, 0.45f, 0.6f),
            cone = 25f, coneRadius = 0.3f });

        // Jump and landing dust: soft grey puffs, normal blending (not glowing)
        lib.dust = Build("FX_Dust", alpha, new Fx {
            count = 8, life = new Vector2(0.25f, 0.45f), speed = new Vector2(0.8f, 2f),
            size = new Vector2(0.15f, 0.3f), colA = new Color(0.9f, 0.85f, 0.75f, 0.8f), colB = new Color(0.7f, 0.65f, 0.55f, 0.6f),
            cone = 80f, coneRadius = 0.25f });

        // Win: colourful confetti with gravity
        lib.win = Build("FX_Win", alpha, new Fx {
            count = 40, secondBurst = 30, duration = 1.2f, life = new Vector2(1f, 1.8f), speed = new Vector2(6f, 10f),
            size = new Vector2(0.15f, 0.3f), confetti = true, gravity = 0.8f, cone = 35f, coneRadius = 0.5f, maxParticles = 100 });

        EditorUtility.SetDirty(lib);
        AssetDatabase.SaveAssets();
        Debug.Log("Juice Pass: effect prefabs in " + PrefabDir);
    }

    class Fx
    {
        public int count = 16, secondBurst, maxParticles = 50;
        public float duration = 0.5f, gravity, cone, coneRadius = 0.05f;
        public Vector2 life, speed, size;
        public Color colA = Color.white, colB = Color.white;
        public bool stretch, confetti;
    }

    static ParticleSystem Build(string name, Material mat, Fx f)
    {
        var go = new GameObject(name);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = f.duration;
        main.loop = false;                                                   // a hit happens once
        main.startLifetime = new ParticleSystem.MinMaxCurve(f.life.x, f.life.y);
        main.startSpeed = new ParticleSystem.MinMaxCurve(f.speed.x, f.speed.y);
        main.startSize = new ParticleSystem.MinMaxCurve(f.size.x, f.size.y);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = f.gravity;
        main.maxParticles = f.maxParticles;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;                  // removes itself when done
        main.playOnAwake = true;
        main.startColor = f.confetti
            ? new ParticleSystem.MinMaxGradient(Confetti()) { mode = ParticleSystemGradientMode.RandomColor }
            : new ParticleSystem.MinMaxGradient(f.colA, f.colB);

        var em = ps.emission;
        em.rateOverTime = 0f;
        if (f.secondBurst > 0)
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)f.count), new ParticleSystem.Burst(0.25f, (short)f.secondBurst) });
        else
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)f.count) });

        var shape = ps.shape;
        if (f.cone > 0f)
        {
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = f.cone;
            shape.radius = f.coneRadius;
            shape.rotation = new Vector3(-90f, 0f, 0f);   // cone points up (+Y)
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Circle;   // flat ring in the XY plane = faces the 2D camera
            shape.radius = f.coneRadius;
        }

        var col = ps.colorOverLifetime;      // fade out, no popping
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        if (!f.confetti)
        {
            var sol = ps.sizeOverLifetime;   // sparks shrink as they die
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        }

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.sortingOrder = 50;                 // above characters and tiles
        if (f.stretch)
        {
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.04f;
            r.lengthScale = 1.5f;
        }
        r.maxParticleSize = 0.1f;            // never a big particle covering the screen

        string path = PrefabDir + "/" + name + ".prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab.GetComponent<ParticleSystem>();
    }

    static Gradient Confetti()
    {
        var g = new Gradient();
        g.SetKeys(new[] {
                new GradientColorKey(new Color(1f, 0.38f, 0f), 0f),
                new GradientColorKey(new Color(1f, 0.85f, 0.2f), 0.25f),
                new GradientColorKey(new Color(0.3f, 0.8f, 0.4f), 0.5f),
                new GradientColorKey(new Color(0.3f, 0.6f, 1f), 0.75f),
                new GradientColorKey(new Color(1f, 0.4f, 0.7f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        return g;
    }

    static Texture2D CreateSoftDot()
    {
        string path = FxDir + "/SoftDot.png";
        if (!File.Exists(path))
        {
            const int n = 64;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float a = Mathf.Clamp01(1f - d);
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
            File.WriteAllBytes(path, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // URP Particles Unlit, Transparent. Additive = bright glowing sparks.
    static Material CreateParticleMaterial(string name, Texture2D tex, bool additive)
    {
        string path = FxDir + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (mat == null)
        {
            mat = new Material(sh);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = sh;
        mat.SetTexture("_BaseMap", tex);
        // HDR colour above 1: only the effects pass the Bloom threshold and glow
        mat.SetColor("_BaseColor", additive ? new Color(1.6f, 1.6f, 1.6f, 1f) : Color.white);
        mat.SetFloat("_Surface", 1f);                          // Transparent
        mat.SetFloat("_Blend", additive ? 2f : 0f);            // 2 = Additive, 0 = Alpha
        mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", additive ? (float)UnityEngine.Rendering.BlendMode.One
                                           : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_DstBlendAlpha", additive ? (float)UnityEngine.Rendering.BlendMode.One
                                                : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0f);
        mat.SetFloat("_Cull", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // ---------- 2. Post-processing ----------

    [MenuItem("Tools/Juice Pass/2. Create Volume Profile")]
    public static VolumeProfile CreateVolumeProfile()
    {
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
        }

        // Bloom: only pixels brighter than 1 (our HDR sparks), light for mobile
        var bloom = Get<Bloom>(profile);
        bloom.threshold.Override(1f);
        bloom.intensity.Override(0.6f);
        bloom.scatter.Override(0.6f);
        bloom.highQualityFiltering.Override(false);
        bloom.downscale.Override(BloomDownscaleMode.Quarter);

        // Color: a bit more contrast and colour, light warm tint
        var color = Get<ColorAdjustments>(profile);
        color.contrast.Override(12f);
        color.saturation.Override(8f);
        color.colorFilter.Override(new Color(1f, 0.97f, 0.92f));

        // Vignette: soft dark corners, does not reach the controls
        var vig = Get<Vignette>(profile);
        vig.intensity.Override(0.25f);
        vig.smoothness.Override(0.4f);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    static T Get<T>(VolumeProfile p) where T : VolumeComponent
    {
        if (p.TryGet(out T c)) return c;
        c = p.Add<T>(false);
        c.name = typeof(T).Name;
        AssetDatabase.AddObjectToAsset(c, p);   // sub-asset, or it is lost on reload
        return c;
    }

    [MenuItem("Tools/Juice Pass/3. Add Volume to Scenes")]
    public static void SetUpScenes()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile == null) profile = CreateVolumeProfile();
        string back = EditorSceneManager.GetActiveScene().path;

        foreach (var s in EditorBuildSettings.scenes)
        {
            if (!s.enabled) continue;
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);

            // 1. Camera: tick Post Processing, or nothing shows
            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                var data = cam.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = true;
                cam.allowHDR = true;
                EditorUtility.SetDirty(data);
                EditorUtility.SetDirty(cam);
            }

            // 2. Global Volume with our profile
            var existing = GameObject.Find("Juice Volume");
            var go = existing != null ? existing : new GameObject("Juice Volume");
            var vol = go.GetComponent<Volume>();
            if (vol == null) vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 1f;
            vol.sharedProfile = profile;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(back)) EditorSceneManager.OpenScene(back);
        Debug.Log("Juice Pass: Juice Volume added, camera Post Processing on, in every build scene.");
    }

    // ---------- 3. Hit flash material ----------

    [MenuItem("Tools/Juice Pass/4. Apply HitFlash Material (after you build the Shader Graph)")]
    public static void ApplyHitFlashMaterial()
    {
        Shader sh = Shader.Find(FlashShaderName);
        if (sh == null)
        {
            Debug.LogWarning("Juice Pass: shader '" + FlashShaderName + "' not found. Build Assets/Shaders/HitFlash.shadergraph " +
                             "(see JUICE_PASS.md), then run Tools > Juice Pass > 4 again. Until then HitFlash uses a red tint.");
            return;
        }

        Directory.CreateDirectory(FxDir);
        string path = FxDir + "/HitFlash.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(sh);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = sh;
        AssetDatabase.SaveAssets();

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string back = EditorSceneManager.GetActiveScene().path;
        foreach (var s in EditorBuildSettings.scenes)
        {
            if (!s.enabled) continue;
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            bool changed = false;
            foreach (var p in Object.FindObjectsByType<Player2D>(FindObjectsSortMode.None)) changed |= SetMat(p.gameObject, mat);
            foreach (var b in Object.FindObjectsByType<Boss>(FindObjectsSortMode.None)) changed |= SetMat(b.gameObject, mat);
            if (changed)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }
        if (!string.IsNullOrEmpty(back)) EditorSceneManager.OpenScene(back);
        Debug.Log("Juice Pass: HitFlash material on the Player and the Boss.");
    }

    static bool SetMat(GameObject go, Material mat)
    {
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr == null || sr.sharedMaterial == mat) return false;
        Undo.RecordObject(sr, "HitFlash material");
        sr.sharedMaterial = mat;
        if (go.GetComponent<HitFlash>() == null) go.AddComponent<HitFlash>();
        return true;
    }
}
