using UnityEngine;

public class BombHazard : Hazard
{
    public GameObject explosionPrefab;
    public AudioClip explosionClip;
    public AudioClip incomingClip;   

    protected override void Start()
    {
        base.Start();
        SfxHub.Play(incomingClip, 0.8f);
        Invoke(nameof(Explode), 2f);
    }

    void Explode()
    {
        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 1f);
        }
        SfxHub.Play(explosionClip);   
        Destroy(gameObject);
    }

    protected override void OnHitPlayer(Health p)
    {
        CancelInvoke();
        p.TakeDamage(2);
    }
}