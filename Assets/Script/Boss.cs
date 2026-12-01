using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Boss : MonoBehaviour
{
    public int maxHp = 10;
    public Slider hpBar;
    public GameObject warningPrefab;
    public GameObject rainPrefab;
    public Fireball fireballPrefab;
    public float arenaLeft = -8f;
    public float arenaRight = 8f;
    public float rainY = 7f;
    public float baseAngle = 180f;
    public AudioClip hitClip;
    public AudioClip rainWarnClip;
    public AudioClip fanClip;

    [Header("Difficulty (phase 1 / phase 2 = below half HP)")]
    public float startDelay = 1.2f;
    public float pausePhase1 = 1.3f, pausePhase2 = 0.6f;   // rest between attacks
    public float rainWarnTime = 0.75f;                       // how long the red warning shows
    public int rainPhase1 = 3, rainPhase2 = 5;
    public int fanPhase1 = 5, fanPhase2 = 7;
    public float spreadPhase1 = 35f, spreadPhase2 = 55f;
    public float fireballSpeed = 7.5f;
    public int burstPhase1 = 3, burstPhase2 = 5;              // aimed shots in a row
    public float burstGap = 0.18f;

    int hp;
    Transform player;
    SpriteRenderer sr;
    HitFlash flash;

    bool Phase2 => hp <= maxHp / 2;

    void Start()
    {
        hp = maxHp;
        sr = GetComponent<SpriteRenderer>();
        flash = GetComponent<HitFlash>();
        if (flash == null) flash = gameObject.AddComponent<HitFlash>();
        hpBar.maxValue = maxHp;
        hpBar.value = hp;
        var p = FindFirstObjectByType<Player2D>();
        if (p != null) player = p.transform;
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(startDelay);
        while (true)
        {
            yield return FireRain();
            yield return new WaitForSeconds(Phase2 ? pausePhase2 : pausePhase1);
            FireFan();
            yield return new WaitForSeconds(Phase2 ? pausePhase2 : pausePhase1);
            yield return AimedBurst();
            yield return new WaitForSeconds(Phase2 ? pausePhase2 : pausePhase1);
        }
    }

    IEnumerator FireRain()
    {
        int count = Phase2 ? rainPhase2 : rainPhase1;
        float[] xs = new float[count];
        GameObject[] marks = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            // the first drop always falls where the player stands
            xs[i] = (i == 0 && player != null) ? Mathf.Clamp(player.position.x, arenaLeft, arenaRight) : Random.Range(arenaLeft, arenaRight);
            marks[i] = Instantiate(warningPrefab, new Vector3(xs[i], 0f, 0f), Quaternion.identity);
        }

        yield return new WaitForSeconds(rainWarnTime);

        for (int i = 0; i < count; i++)
        {
            Destroy(marks[i]);
            Instantiate(rainPrefab, new Vector3(xs[i], rainY, 0f), Quaternion.identity);
        }
    }

    void FireFan()
    {
        int count = Phase2 ? fanPhase2 : fanPhase1;
        float spread = Phase2 ? spreadPhase2 : spreadPhase1;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            float angle = baseAngle + Mathf.Lerp(-spread, spread, t);
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            Fireball f = Instantiate(fireballPrefab, transform.position, Quaternion.identity);
            f.velocity = dir * fireballSpeed;
        }
    }

    // quick shots straight at the player
    IEnumerator AimedBurst()
    {
        int count = Phase2 ? burstPhase2 : burstPhase1;
        for (int i = 0; i < count; i++)
        {
            if (player == null) yield break;
            Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
            Fireball f = Instantiate(fireballPrefab, transform.position, Quaternion.identity);
            f.velocity = dir * (fireballSpeed + 1.5f);
            yield return new WaitForSeconds(burstGap);
        }
    }

    public void TakeHit()
    {
        if (hp <= 0) return;
        hp--;
        hpBar.value = hp;
        SfxHub.Play(hitClip);
        flash.Flash();
        if (hp <= 0)
        {
            SfxHub.Death();
            DeathRoutine();
            return;
        }
        CameraShake.Shake(0.15f, 0.1f);   // a normal hit: small shake
        HitStop.Freeze(0.05f);
    }

    // Big event, big effect: explosion and a strong shake, then the Win scene.
    void DeathRoutine()
    {
        StopAllCoroutines();   // no more attacks
        StartCoroutine(LoadWinLater());
    }

    IEnumerator LoadWinLater()
    {
        JuiceFx.BossDeath(transform.position);
        CameraShake.Shake(0.4f, 0.3f);
        HitStop.Freeze(0.08f);
        yield return new WaitForSecondsRealtime(0.1f);
        sr.enabled = false;
        foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
        yield return new WaitForSecondsRealtime(JuiceSwitch.On ? 1f : 0f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Win");
    }
}