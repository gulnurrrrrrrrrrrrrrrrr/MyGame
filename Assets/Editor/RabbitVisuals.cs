using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Visual pass for Rabbit Adventure. Changes only what the player sees:
// sprites, tiled terrain (same collider sizes), background, decor without colliders,
// and a few object coordinates that were overlapping or out of place.
// Tools > Rabbit Visuals > Apply All  (safe to run again: it rebuilds its own objects).
public static class RabbitVisuals
{
    const string V = "Assets/Art/Visual/";
    static readonly string[] Levels = { "Assets/Scenes/Level1.unity", "Assets/Scenes/Level2.unity", "Assets/Scenes/Level3.unity" };

    // ---------------------------------------------------------------- entry points
    [MenuItem("Tools/Rabbit Visuals/Apply All")]
    public static void ApplyAll()
    {
        AssetDatabase.Refresh();
        ImportSettings();
        Animations();
        Prefabs();
        foreach (var path in Levels) ApplyLevel(path);
        foreach (var path in new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/LevelSelect.unity", "Assets/Scenes/Win.unity" }) ApplyMenu(path);
        Report();
        AssetDatabase.SaveAssets();
        Debug.Log("[RabbitVisuals] Apply All finished");
    }

    public static void BatchApply() { ApplyAll(); BatchCapture(); }

    public static void BatchCapture()
    {
        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Shots"));
        Directory.CreateDirectory(dir);
        Capture(dir);
    }

    // ---------------------------------------------------------------- import
    static void ImportSettings()
    {
        EnsurePixel();
        Vector2 c = new Vector2(0.5f, 0.5f), bottom = new Vector2(0.5f, 0f);
        Imp("ground.png", 128, new Vector4(16, 0, 16, 44), c);
        Imp("soil.png", 128, new Vector4(4, 0, 4, 0), c);
        Imp("platform.png", 128, new Vector4(20, 0, 20, 0), c);
        Imp("platform_under.png", 128, new Vector4(32, 0, 32, 0), c);
        Imp("ui_button.png", 100, new Vector4(40, 40, 40, 40), c);
        Imp("win_bg.png", 100, Vector4.zero, c);
        Imp("wall.png", 128, new Vector4(14, 0, 14, 28), c);
        Imp("exit_door.png", 128, Vector4.zero, c);
        Imp("boss.png", 256, Vector4.zero, c);
        foreach (var f in new[] { "heart.png", "rock.png", "bomb.png", "shot_carrot.png", "shot_enemy.png", "fireball.png" }) Imp(f, 128, Vector4.zero, c);
        foreach (var f in new[] { "bg_sky.png", "bg_hills_far.png", "bg_hills_near.png" }) Imp(f, 64, Vector4.zero, c);
        Imp("bg_sun.png", 100, Vector4.zero, c);
        for (int i = 0; i < 3; i++) Imp("bg_cloud" + i + ".png", 100, Vector4.zero, c);
        foreach (var f in new[] { "tree0", "tree1", "bush", "flowers", "tuft", "mushroom", "stone", "fence" }) Imp("Decor/" + f + ".png", 100, Vector4.zero, bottom);
        if (File.Exists(V + "menu_bg.png")) Imp("menu_bg.png", 100, Vector4.zero, c);
        Imp("bg_pixel.png", 64, Vector4.zero, c);
        // pixel art: no smoothing
        foreach (var f in new[] { "bg_pixel.png", "ground.png", "soil.png", "platform.png", "platform_under.png", "wall.png", "exit_door.png", "boss.png",
            "heart.png", "rock.png", "bomb.png", "shot_carrot.png", "shot_enemy.png", "fireball.png",
            "Decor/bush.png", "Decor/flowers.png", "Decor/tuft.png", "Decor/mushroom.png", "Decor/stone.png" }) Point(V + f);
        Point("Assets/Sprites/coin_spin_6f.png");
        Point("Assets/Sprites/fire_6f.png");
        Imp("boss.png", 72, Vector4.zero, c);
        Point(V + "boss.png");
        Characters();
    }

    static void Point(string path)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null || ti.filterMode == FilterMode.Point) return;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
    }

    // ---------------------------------------------------------------- characters (provided pixel art)
    const string C = "Assets/Art/Characters/";

    // rabbit: 32x32 frames, PPU 16 (1.4 units with ears, body as wide as the 1.22 collider).
    // Pivot: the body centre, 0.665 units (half the 1.33 collider) above the feet row of that strip.
    static void Characters()
    {
        Slice(C + "rabbit_idle.png", 16, 32, 32, 8, 1, 1, new Vector2(11.5f / 32f, (5f + 0.665f * 16f) / 32f), "rabbit_idle");
        Slice(C + "rabbit_run.png", 16, 32, 32, 7, 1, 1, new Vector2(10f / 32f, (0f + 0.665f * 16f) / 32f), "rabbit_run");
        Slice(C + "rabbit_jump.png", 16, 32, 32, 5, 1, 1, new Vector2(12f / 32f, (6f + 0.665f * 16f) / 32f), "rabbit_jump");
        Slice(C + "rabbit_hurt.png", 16, 32, 32, 3, 1, 1, new Vector2(15f / 32f, (0f + 0.665f * 16f) / 32f), "rabbit_hurt");
        // fox: 64x64 frames on a 65 px pitch, 15 per row, PPU 26 (about 1.8 units tall). Pivot: bottom centre at the feet.
        Slice(C + "fox.png", 26, 64, 64, 15, 4, 65, new Vector2(0.47f, 8f / 64f), "fox");
    }

#pragma warning disable 618
    static void Slice(string path, float ppu, int fw, int fh, int cols, int rows, int pitch, Vector2 pivot, string prefix)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogWarning("[RabbitVisuals] missing " + path); return; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = ppu;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        int texH = rows * pitch;
        ti.GetSourceTextureWidthAndHeight(out int tw, out int th);
        var list = new List<SpriteMetaData>();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                int x = c * (pitch == 1 ? fw : pitch), yTop = r * (pitch == 1 ? fh : pitch);
                if (x + fw > tw || yTop + fh > th) continue;
                var md = new SpriteMetaData();
                md.name = prefix + "_" + r + "_" + c;
                md.rect = new Rect(x, th - yTop - fh, fw, fh);
                md.alignment = (int)SpriteAlignment.Custom;
                // the fox run row stands 2 px lower in its frames
                md.pivot = (prefix == "fox" && r == 1) ? new Vector2(pivot.x, 6f / 64f) : pivot;
                list.Add(md);
            }
        ti.spritesheet = list.ToArray();
        ti.SaveAndReimport();
    }
#pragma warning restore 618

    static Sprite F(string sheet, int r, int c)
    {
        string name = sheet + "_" + r + "_" + c;
        return AssetDatabase.LoadAllAssetsAtPath(C + sheet + ".png").OfType<Sprite>().FirstOrDefault(x => x.name == name);
    }

    static Sprite[] Row(string sheet, int r, int from, int to)
    {
        var l = new List<Sprite>();
        for (int c = from; c <= to; c++) l.Add(F(sheet, r, c));
        return l.ToArray();
    }

    static void SetClip(string path, Sprite[] frames, float fps)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { Debug.LogWarning("[RabbitVisuals] no clip " + path); return; }
        var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).FirstOrDefault(b => b.propertyName == "m_Sprite");
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i < frames.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
        keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = frames[frames.Length - 1] };
        clip.frameRate = fps;
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        EditorUtility.SetDirty(clip);
    }

    static void Animations()
    {
        SetClip("Assets/Sprites/Idle.anim", Row("rabbit_idle", 0, 0, 7), 8);
        SetClip("Assets/Sprites/Walk.anim", Row("rabbit_run", 0, 0, 6), 12);
        SetClip("Assets/Sprites/jump.anim", new[] { F("rabbit_jump", 0, 2) }, 8);
        SetClip("Assets/Sprites/Enemy_Walk.anim", Row("fox", 1, 3, 10), 12);
        SetClip("Assets/Sprites/Enemy_Stance.anim", Row("fox", 2, 0, 13), 10);
        AssetDatabase.SaveAssets();
    }

    // replace the first frame shown before the Animator starts
    static void SwapCharacterSprite(SpriteRenderer sr)
    {
        if (sr == null || sr.sprite == null) return;
        string t = sr.sprite.texture.name;
        if (t.StartsWith("player_")) { sr.sprite = F("rabbit_idle", 0, 0); EditorUtility.SetDirty(sr); }
        else if (t.StartsWith("samurai_")) { sr.sprite = F("fox", 2, 0); EditorUtility.SetDirty(sr); }
    }



    static void EnsurePixel()
    {
        string path = V + "px.png";
        if (File.Exists(path)) return;
        var t = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) t.SetPixel(x, y, Color.white);
        File.WriteAllBytes(path, t.EncodeToPNG());
        Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);
        Imp("px.png", 4, Vector4.zero, new Vector2(0.5f, 0.5f));
    }

    static void Imp(string file, float ppu, Vector4 border, Vector2 pivot)
    {
        string path = V + file;
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogWarning("[RabbitVisuals] missing " + path); return; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = ppu;
        ti.filterMode = FilterMode.Bilinear;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.wrapMode = TextureWrapMode.Clamp;
        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;      // needed for Tiled draw mode
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        s.spriteBorder = border;
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
    }

    static Sprite S(string file) { return AssetDatabase.LoadAssetAtPath<Sprite>(V + file); }

    // ---------------------------------------------------------------- prefabs
    static void Prefabs()
    {
        SetPrefabSprite("Assets/Prefabs/HeartPrefab.prefab", "heart.png");
        SetPrefabSprite("Assets/Prefabs/RockPrefab.prefab", "rock.png");
        SetPrefabSprite("Assets/Prefabs/BombPrefab.prefab", "bomb.png");
        SetPrefabSprite("Assets/Prefabs/Bullet.prefab", "shot_carrot.png");
        SetPrefabSprite("Assets/Prefabs/EnemyShotPrefab.prefab", "shot_enemy.png");
        SetPrefabSprite("Assets/Prefabs/FireballPrefab.prefab", "fireball.png");
        foreach (var e in new[] { "Patroller", "Charger", "Shooter" })
        {
            string path = "Assets/Prefabs/" + e + ".prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true)) SwapCharacterSprite(sr);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void SetPrefabSprite(string prefab, string sprite)
    {
        var root = PrefabUtility.LoadPrefabContents(prefab);
        var sr = root.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = S(sprite);
            sr.color = Color.white;
            sr.sortingOrder = Mathf.Max(sr.sortingOrder, 2);   // projectiles and pickups above decor
        }
        PrefabUtility.SaveAsPrefabAsset(root, prefab);
        PrefabUtility.UnloadPrefabContents(root);
    }

    // ---------------------------------------------------------------- levels
    static void ApplyLevel(string path)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        string name = scene.name;

        // 1. old generated objects out (re-runnable)
        foreach (var n in new[] { "Background", "Level Visuals" })
        {
            var old = GameObject.Find(n);
            if (old != null) Object.DestroyImmediate(old);
        }

        // 2. coordinate fixes
        FixLayout(name);

        // 3. terrain: stretched tile -> tiled sprite, collider sizes unchanged in world units
        var terrain = new List<SpriteRenderer>();
        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToList())
        {
            if (sr == null || sr.sprite == null) continue;   // an old Underside removed earlier in this loop
            string tex = sr.sprite.texture.name;
            if (tex != "tile_0005" && tex != "ground" && tex != "platform" && tex != "wall") continue;
            string n = sr.gameObject.name.ToLower();
            Vector3 sz = Vector3.Scale(sr.sprite.bounds.size, sr.transform.localScale);
            if (sr.drawMode != SpriteDrawMode.Simple) sz = sr.size;
            Sprite sp;
            if (n.Contains("wall") || sz.y > sz.x * 2f) sp = S("wall.png");
            else if (n.Contains("ground")) sp = S("ground.png");
            else sp = S("platform.png");
            ToTiled(sr, sp, new Vector2(sz.x, sz.y));
            sz = sr.size;
            terrain.Add(sr);
            var oldUnder = sr.transform.Find("Underside");
            if (oldUnder != null) Object.DestroyImmediate(oldUnder.gameObject);
            if (sp == S("platform.png"))
            {
                // earth clump under the floating platform, no collider; moves with moving platforms
                var under = new GameObject("Underside");
                under.transform.SetParent(sr.transform, false);
                under.transform.localPosition = new Vector3(0, -sz.y / 2f - 0.25f / 2f + 0.02f, 0);   // 0.25 tall: the fox walks under Platform_1 without touching it
                var u = under.AddComponent<SpriteRenderer>();
                u.sprite = S("platform_under.png");
                u.drawMode = SpriteDrawMode.Tiled; u.tileMode = SpriteTileMode.Continuous;
                u.size = new Vector2(Mathf.Max(sz.x - 0.1f, 0.8f), 0.25f);
                u.sortingOrder = sr.sortingOrder - 1;
            }
        }

        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) SwapCharacterSprite(sr);

        // 4. other sprite swaps
        var exit = Object.FindFirstObjectByType<LevelExit>();
        if (exit != null) { var sr = exit.GetComponent<SpriteRenderer>(); sr.sprite = S("exit_door.png"); }
        var boss = Object.FindFirstObjectByType<Boss>();
        if (boss != null) { var sr = boss.GetComponent<SpriteRenderer>(); sr.sprite = S("boss.png"); sr.color = Color.white; }
        foreach (var img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (img.sprite != null && img.sprite.texture.name == "tile_0044") img.sprite = S("heart.png");
        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (sr.sprite != null && sr.sprite.texture.name == "tile_0044") sr.sprite = S("heart.png");

        // 5. background + decor
        var cam = Camera.main;
        if (cam != null)
        {
            cam.backgroundColor = new Color(0.84f, 0.95f, 1f);
            EditorUtility.SetDirty(cam);
        }
        BuildBackground();
        BuildDecor(name, terrain);
        StyleUI(null);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void ToTiled(SpriteRenderer sr, Sprite sp, Vector2 size)
    {
        var t = sr.transform;
        Vector3 sc = t.localScale;
        if (sc != Vector3.one)
        {
            foreach (var box in sr.GetComponents<BoxCollider2D>())
            {
                box.size = Vector2.Scale(box.size, sc);
                box.offset = Vector2.Scale(box.offset, sc);
                EditorUtility.SetDirty(box);
            }
            foreach (Transform ch in t)
            {
                ch.localPosition = Vector3.Scale(ch.localPosition, sc);
                ch.localScale = Vector3.Scale(ch.localScale, sc);
            }
            t.localScale = Vector3.one;
        }
        sr.sprite = sp;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = size;
        // the picture is exactly the collider: what you see is what you stand on
        var bx = sr.GetComponent<BoxCollider2D>();
        if (bx != null) sr.size = bx.size;
        sr.color = Color.white;
        EditorUtility.SetDirty(sr);
        EditorUtility.SetDirty(t);
    }

    static void SetPos(string obj, float x, float y)
    {
        var go = GameObject.Find(obj);
        if (go == null) { Debug.LogWarning("[RabbitVisuals] not found: " + obj); return; }
        go.transform.position = new Vector3(x, y, go.transform.position.z);
        EditorUtility.SetDirty(go.transform);
    }

    static void FixLayout(string scene)
    {
        if (scene == "Level1")
        {
            // Platform_1 top was 2.73 above the ground (max jump 2.45): lowered so it can be stood on
            SetPos("Platform_1", 4f, 0.15f);
            SetPos("Coin", 4f, 1.3f);
            // Exit was sunk 0.5 into the ground
            SetPos("Exit", 52f, -0.5f);
            // a required coin floated alone at the edge of jump height
            SetPos("Coin (4)", 36.5f, 0.5f);
            // fires stood 0.4 inside the ground
            foreach (var n in new[] { "FireHazard", "FireHazard (1)", "FireHazard (2)" })
            {
                var f = GameObject.Find(n); if (f != null) SetPos(n, f.transform.position.x, -2.12f);
            }
        }
        else if (scene == "Level2")
        {
            // coin was 3.0 above the moving platform: out of reach
            SetPos("Coin (2)", 18f, 1.2f);
            foreach (var n in new[] { "FireHazard", "FireHazard (1)" })
            {
                var f = GameObject.Find(n); if (f != null) SetPos(n, f.transform.position.x, -2.6f);
            }
        }
        else if (scene == "Level3")
        {
            // moving platform drove into the boss (reached x 8.5, boss starts at 7.5)
            SetPos("Platform_2", 2.5f, -0.5f);
            // extra platforms out: the unreachable ground behind the right wall and the static ledge.
            // Only the moving platform is left as high ground.
            foreach (var n in new[] { "Ground_3", "Ground_4", "Platform_1" })
            {
                var go = GameObject.Find(n);
                if (go != null) { Object.DestroyImmediate(go); Debug.Log("[RabbitVisuals] Level3 removed " + n); }
            }
            var boss = Object.FindFirstObjectByType<Boss>();
            if (boss != null)
            {
                boss.maxHp = 14;              // was 10
                boss.arenaLeft = -11f;        // rain covers the whole arena, not only the middle
                boss.arenaRight = 7f;
                EditorUtility.SetDirty(boss);
            }
            // arena fits one screen: the camera no longer slides to the empty area behind the right wall
            var follow = Object.FindFirstObjectByType<CameraFollow>();
            if (follow != null) { follow.maxX = 0f; EditorUtility.SetDirty(follow); }
        }
    }

    // ---------------------------------------------------------------- menus and UI
    static void ApplyMenu(string path)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        StyleUI(S(scene.name == "Win" ? "win_bg.png" : "menu_bg.png"));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static readonly HashSet<string> DefaultUiSprites = new HashSet<string> { "UISprite", "Background", "InputFieldBackground", "Knob" };

    static void StyleUI(Sprite background)
    {
        // full-screen background picture behind the menu
        if (background != null)
        {
            bool found = false;
            foreach (var cv in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!cv.isRootCanvas) continue;
                foreach (Transform ch in cv.transform)
                {
                    var img = ch.GetComponent<Image>();
                    var rt = ch as RectTransform;
                    if (img == null || ch.GetComponent<Selectable>() != null || rt == null) continue;
                    if (rt.anchorMin != Vector2.zero || rt.anchorMax != Vector2.one) continue;
                    SetBg(img, background); found = true;
                    Debug.Log("[RabbitVisuals] menu background on " + ch.name);
                    break;
                }
                if (!found)
                {
                    var go = new GameObject("Background", typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(cv.transform, false);
                    go.transform.SetAsFirstSibling();
                    var rt = (RectTransform)go.transform;
                    rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                    SetBg(go.GetComponent<Image>(), background); found = true;
                    Debug.Log("[RabbitVisuals] menu background created in " + cv.name);
                }
                break;
            }
        }

        // rounded cartoon buttons (the colour tint of each button stays)
        foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var img = b.targetGraphic as Image;
            if (img == null) continue;
            if (img.sprite != null && !DefaultUiSprites.Contains(img.sprite.name) && img.sprite != S("ui_button.png")) continue;
            img.sprite = S("ui_button.png");
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1.6f;
            EditorUtility.SetDirty(img);
        }

        // dark outline on labels that sit on the picture (not on button labels)
        foreach (var t in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t.GetComponentInParent<Selectable>(true) != null || t.font == null) continue;
            var mat = OutlineMaterial(t.font);
            if (t.fontSharedMaterial != t.font.material && t.fontSharedMaterial != mat) continue;   // keep custom materials
            t.fontSharedMaterial = mat;
            EditorUtility.SetDirty(t);
        }
    }

    static void SetBg(Image img, Sprite sp)
    {
        img.sprite = sp; img.color = Color.white; img.type = Image.Type.Simple; img.preserveAspect = false;
        var fit = img.GetComponent<AspectRatioFitter>();
        if (fit == null) fit = img.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = 16f / 9f;
        EditorUtility.SetDirty(img);
    }

    static Material OutlineMaterial(TMP_FontAsset font)
    {
        string path = V + "TMP_Outline_" + font.name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) return mat;
        mat = new Material(font.material);
        mat.EnableKeyword("OUTLINE_ON");
        mat.SetFloat("_OutlineWidth", 0.22f);
        mat.SetColor("_OutlineColor", new Color32(0x3A, 0x2E, 0x39, 255));
        mat.SetFloat("_FaceDilate", 0.1f);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    // ---------------------------------------------------------------- background
    static readonly Color HillFarFill = new Color32(0xA9, 0xD9, 0xB9, 255);
    static readonly Color HillNearFill = new Color32(0x86, 0xC8, 0x78, 255);

    static void BuildBackground()
    {
        var root = new GameObject("Background");
        var cam = Camera.main;
        float half = cam != null ? (cam.GetComponent<CameraFit>() != null ? cam.GetComponent<CameraFit>().minHeight / 2f : cam.orthographicSize) : 5f;
        // wide enough for a 20:9 phone plus the slow parallax drift; the picture is square (16 x 16 units at PPU 64)
        float width = half * 2f * 2.4f + 4f;
        float size = Mathf.Max(width, half * 2f + 1f);
        var layer = Layer(root, "Sky", 0.96f);
        var sky = Spr(layer, "Pixel Sky", S("bg_pixel.png"), Vector3.zero, -100);
        float k = size / 16f;
        sky.transform.localScale = new Vector3(k, k, 1);
        // forest edge (41 % from the bottom of the picture) just above the ground line
        float bottom = -0.6f - 0.41f * size;
        sky.transform.localPosition = new Vector3(0, bottom + size / 2f, 0);
        // below the picture: the same dark forest colour, so deep pits never show empty space
        Fill(layer, "Forest Fill", new Vector3(0, bottom - 10f), new Vector2(size, 20f), new Color32(0x0C, 0x24, 0x22, 255), -100);
    }

    static GameObject Layer(GameObject root, string name, float factor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        var p = go.AddComponent<ParallaxLayer>();
        p.factor = factor;
        p.baseX = 0f;
        return go;
    }

    static SpriteRenderer Spr(GameObject parent, string name, Sprite sp, Vector3 pos, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = order;
        return sr;
    }

    static SpriteRenderer Fill(GameObject parent, string name, Vector3 pos, Vector2 size, Color c, int order)
    {
        var sr = Spr(parent, name, S("px.png"), pos, order);
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = size;
        sr.color = c;
        return sr;
    }

    // ---------------------------------------------------------------- decor
    static void BuildDecor(string scene, List<SpriteRenderer> terrain)
    {
        var root = new GameObject("Level Visuals");
        var soilRoot = new GameObject("Soil"); soilRoot.transform.SetParent(root.transform, false);
        var decoRoot = new GameObject("Decor"); decoRoot.transform.SetParent(root.transform, false);

        // places to keep clear: hazards, exit, enemies, boss, walls
        var hazards = new List<Bounds>();
        foreach (var h in Object.FindObjectsByType<Spikes>(FindObjectsSortMode.None)) hazards.Add(Bounds(h.gameObject));
        var exit = Object.FindFirstObjectByType<LevelExit>(); if (exit != null) hazards.Add(Bounds(exit.gameObject));
        var bigClear = new List<Bounds>(hazards);
        foreach (var e in Object.FindObjectsByType<EnemyBase>(FindObjectsSortMode.None)) bigClear.Add(Bounds(e.gameObject));
        foreach (var e in Object.FindObjectsByType<EnemyPatrol>(FindObjectsSortMode.None)) bigClear.Add(Bounds(e.gameObject));
        var boss = Object.FindFirstObjectByType<Boss>(); if (boss != null) bigClear.Add(Bounds(boss.gameObject));
        var walls = terrain.Where(t => t.sprite.texture.name == "wall").Select(t => t.bounds).ToList();

        var rnd = new System.Random(scene.GetHashCode() & 0x7fffffff);
        float R(float a, float b) { return a + (float)rnd.NextDouble() * (b - a); }

        foreach (var t in terrain)
        {
            string tex = t.sprite.texture.name;
            Bounds b = t.bounds;
            if (tex == "ground" || tex == "wall")
            {
                // soil from the bottom of the ground to below the screen
                float top = b.min.y + 0.02f, bottom = -15f;
                if (top > bottom)
                {
                    var soil = Spr(soilRoot, "Soil " + t.name, S("soil.png"), new Vector3(b.center.x, (top + bottom) / 2f), t.sortingOrder - 1);
                    soil.drawMode = SpriteDrawMode.Tiled; soil.size = new Vector2(b.size.x, top - bottom);
                }
            }
            if (tex != "ground") continue;

            float y = b.max.y - 0.1f;
            float lastTree = -999f;
            float x = b.min.x + R(0.5f, 1.2f);
            while (x < b.max.x - 0.5f)
            {
                bool nearWall = walls.Any(w => x > w.min.x - 0.6f && x < w.max.x + 0.6f);
                if (!nearWall)
                {
                    float roll = R(0, 1);
                    string kind; float scale; int order; bool big;
                    if (roll < 0.30f) { kind = "bush"; scale = R(0.55f, 0.75f); order = -14; big = true; }
                    else if (roll < 0.40f) { kind = "stone"; scale = R(0.5f, 0.65f); order = -8; big = false; }
                    else if (roll < 0.62f) { kind = "flowers"; scale = R(0.5f, 0.65f); order = -6; big = false; }
                    else if (roll < 0.80f) { kind = "tuft"; scale = R(0.55f, 0.75f); order = -5; big = false; }
                    else if (roll < 0.90f) { kind = "stone"; scale = R(0.45f, 0.6f); order = -8; big = false; }
                    else { kind = "mushroom"; scale = R(0.35f, 0.45f); order = -7; big = false; }

                    float clear = big ? 1.6f : 0.9f;
                    var list = big ? bigClear : hazards;
                    bool blocked = list.Any(h => x > h.min.x - clear && x < h.max.x + clear);
                    if (!blocked)
                    {
                        var d = Spr(decoRoot, kind, S("Decor/" + kind + ".png"), new Vector3(x, y), order);
                        d.transform.localScale = new Vector3(rnd.Next(2) == 0 ? scale : -scale, scale, 1);
                    }
                }
                x += R(1.1f, 2.6f);
            }
        }
    }

    static Bounds Bounds(GameObject go)
    {
        var r = go.GetComponentInChildren<Renderer>();
        return r != null ? r.bounds : new Bounds(go.transform.position, Vector3.one);
    }

    // ---------------------------------------------------------------- report (for checking the layout)
    [MenuItem("Tools/Rabbit Visuals/Layout Report")]
    public static void Report()
    {
        var sb = new StringBuilder();
        foreach (var path in Levels)
        {
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            sb.AppendLine("=== " + path);
            foreach (var col in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).OrderBy(c => c.transform.position.x))
            {
                Bounds cb = ColliderBounds(col);
                var sr = col.GetComponent<SpriteRenderer>();
                string vis = sr != null ? string.Format("sprite x[{0:F2},{1:F2}] y[{2:F2},{3:F2}]", sr.bounds.min.x, sr.bounds.max.x, sr.bounds.min.y, sr.bounds.max.y) : "";
                sb.AppendLine(string.Format("{0,-22} {1,-16} col x[{2:F2},{3:F2}] y[{4:F2},{5:F2}] trig={6} {7}",
                    col.name, col.GetType().Name, cb.min.x, cb.max.x, cb.min.y, cb.max.y, col.isTrigger, vis));
            }
        }
        string outp = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/layout_report.txt"));
        File.WriteAllText(outp, sb.ToString());
        Debug.Log("[RabbitVisuals] report -> " + outp);
    }

    static Bounds ColliderBounds(Collider2D c)
    {
        var t = c.transform;
        Vector3 ls = t.lossyScale;
        if (c is BoxCollider2D box)
        {
            Vector2 s = Vector2.Scale(box.size, ls), o = Vector2.Scale(box.offset, ls);
            return new Bounds(t.position + (Vector3)o, s);
        }
        if (c is CircleCollider2D cir)
        {
            float r = cir.radius * Mathf.Max(Mathf.Abs(ls.x), Mathf.Abs(ls.y));
            return new Bounds(t.position + (Vector3)Vector2.Scale(cir.offset, ls), new Vector3(r * 2, r * 2));
        }
        if (c is CapsuleCollider2D cap)
            return new Bounds(t.position + (Vector3)Vector2.Scale(cap.offset, ls), Vector2.Scale(cap.size, ls));
        return new Bounds(t.position, Vector3.zero);
    }

    // ---------------------------------------------------------------- screenshots
    static void Capture(string dir)
    {
        var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        bool batcher = urp != null && urp.useSRPBatcher;
        if (urp != null) urp.useSRPBatcher = false;   // offscreen batchmode render binds the wrong sprite textures with it
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToList();
        foreach (var path in scenes)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var cam = Camera.main;
            if (cam == null) continue;
            // show UI in the shot
            foreach (var cv in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (cv.isRootCanvas && cv.renderMode == RenderMode.ScreenSpaceOverlay) { cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = cam; cv.planeDistance = 1f; }

            int w = 1920, h = 1080;
            var fit = cam.GetComponent<CameraFit>();
            if (fit != null) { cam.orthographicSize = fit.minHeight / 2f; w = 2000; h = 1000; }
            var follow = cam.GetComponent<CameraFollow>();
            var player = Object.FindFirstObjectByType<Player2D>();
            if (follow != null)
            {
                float y = cam.transform.position.y;
                float min = follow.minX, max = follow.maxX;
                int shots = Mathf.Max(1, Mathf.CeilToInt((max - min) / 18f) + 1);
                for (int i = 0; i < shots; i++)
                {
                    float x = shots == 1 ? min : Mathf.Lerp(min, max, i / (float)(shots - 1));
                    cam.transform.position = new Vector3(x, y, cam.transform.position.z);
                    foreach (var p in Object.FindObjectsByType<ParallaxLayer>(FindObjectsSortMode.None)) p.Follow(cam);
                    Shot(cam, w, h, Path.Combine(dir, scene.name + "_" + i + ".png"));
                }
                // phone 20:9 view at the start (Level3 has no CameraFit)
                if (fit == null)
                {
                    cam.transform.position = new Vector3(min, y, cam.transform.position.z);
                    foreach (var p in Object.FindObjectsByType<ParallaxLayer>(FindObjectsSortMode.None)) p.Follow(cam);
                    Shot(cam, 2400, 1080, Path.Combine(dir, scene.name + "_phone.png"));
                }
            }
            else Shot(cam, w, h, Path.Combine(dir, scene.name + ".png"));
        }
        if (urp != null) urp.useSRPBatcher = batcher;
        Debug.Log("[RabbitVisuals] screenshots -> " + dir);
    }

    static void Shot(Camera cam, int w, int h, string file)
    {
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        var prevT = cam.targetTexture; var prevRect = cam.rect;
        cam.rect = new Rect(0, 0, 1, 1);
        cam.targetTexture = rt;
        cam.Render();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        File.WriteAllBytes(file, tex.EncodeToPNG());
        RenderTexture.active = null;
        cam.targetTexture = prevT; cam.rect = prevRect;
        Object.DestroyImmediate(rt); Object.DestroyImmediate(tex);
    }
}
