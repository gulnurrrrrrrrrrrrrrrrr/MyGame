using UnityEngine;

// One place that spawns every particle effect.
// The prefabs live in Resources/JuiceLibrary (made by Tools > Juice Pass > Set Up Everything).
public static class JuiceFx
{
    static JuiceLibrary lib;
    static bool loaded;

    static JuiceLibrary Lib
    {
        get
        {
            if (!loaded)
            {
                lib = Resources.Load<JuiceLibrary>("JuiceLibrary");
                loaded = true;
                if (lib == null) Debug.LogWarning("JuiceLibrary not found. Run Tools > Juice Pass > Set Up Everything.");
            }
            return lib;
        }
    }

    public static void Hit(Vector3 p)        => Spawn(Lib ? Lib.hit : null, p);
    public static void BossDeath(Vector3 p)  => Spawn(Lib ? Lib.bossDeath : null, p);
    public static void PlayerHurt(Vector3 p) => Spawn(Lib ? Lib.playerHurt : null, p);
    public static void PlayerDeath(Vector3 p)=> Spawn(Lib ? Lib.playerDeath : null, p);
    public static void Coin(Vector3 p)       => Spawn(Lib ? Lib.coin : null, p);
    public static void Heart(Vector3 p)      => Spawn(Lib ? Lib.heart : null, p);
    public static void Dust(Vector3 p)       => Spawn(Lib ? Lib.dust : null, p);
    public static void Win(Vector3 p)        => Spawn(Lib ? Lib.win : null, p);

    static void Spawn(ParticleSystem prefab, Vector3 p)
    {
        if (prefab == null || !JuiceSwitch.On) return;
        p.z = 0f;
        // Looping off + Stop Action Destroy: the object removes itself
        Object.Instantiate(prefab, p, Quaternion.identity);
    }
}
