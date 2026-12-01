using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int hp = 3;
    public int maxHp = 5;

    public AudioClip hurtClip;
    public AudioClip pickupClip;

    bool invincible;
    bool dead;
    SpriteRenderer sr;
    AudioSource src;
    HitFlash flash;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        src = GetComponent<AudioSource>();
        flash = GetComponent<HitFlash>();
        if (flash == null) flash = gameObject.AddComponent<HitFlash>();
    }

    public void TakeDamage(int dmg)
    {
        if (invincible || dead) return;
        hp -= dmg;
        Debug.Log("HP: " + hp);
        if (src != null && hurtClip != null)
        {
            src.pitch = Random.Range(0.92f, 1.08f);
            src.PlayOneShot(hurtClip);
        }

        if (hp <= 0)
        {
            Die();
            return;
        }
        JuiceFx.PlayerHurt(transform.position);
        if (flash != null) flash.Flash();
        CameraShake.Shake(0.2f, 0.15f);
        HitStop.Freeze(0.05f);
        StartCoroutine(Invincibility());
    }

    public void Configure(int newMaxHp, int startingHp)
    {
        maxHp = newMaxHp;
        hp = Mathf.Min(startingHp, maxHp);
    }

    public void Heal(int amount)
    {
        hp = Mathf.Min(hp + amount, maxHp);
        Debug.Log("HP: " + hp);
        JuiceFx.Heart(transform.position);   // small event: particles only, no shake
    }

    public void PlayPickup()
    {
        if (src != null && pickupClip != null)
        {
            src.pitch = Random.Range(0.92f, 1.08f);
            src.PlayOneShot(pickupClip);
        }
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        for (int i = 0; i < 10; i++)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.2f);
        }
        sr.enabled = true;
        invincible = false;
    }

    public void Die()
    {
        if (dead) return;   
        dead = true;
        SfxHub.Lose();      
        StopAllCoroutines();
        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        JuiceFx.PlayerDeath(transform.position);
        CameraShake.Shake(0.3f, 0.25f);
        if (sr != null) sr.enabled = false;
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false;
        // real time: the restart must happen even if something set timeScale to 0
        yield return new WaitForSecondsRealtime(JuiceSwitch.On ? 0.7f : 0f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}