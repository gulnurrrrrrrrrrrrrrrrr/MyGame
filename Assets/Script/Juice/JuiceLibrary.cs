using UnityEngine;

[CreateAssetMenu(menuName = "Juice/Juice Library")]
public class JuiceLibrary : ScriptableObject
{
    public ParticleSystem hit;          // bullet hits the boss
    public ParticleSystem bossDeath;    // boss defeated
    public ParticleSystem playerHurt;   // player takes damage
    public ParticleSystem playerDeath;  // player dies
    public ParticleSystem coin;         // coin pickup
    public ParticleSystem heart;        // heart pickup
    public ParticleSystem dust;         // jump and landing dust
    public ParticleSystem win;          // level complete / Win screen
}
