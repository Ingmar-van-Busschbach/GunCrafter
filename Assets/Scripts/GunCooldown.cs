using UnityEngine;

[RequireComponent(typeof(Gun))]
[RequireComponent(typeof(GunAudio))]
public class GunCooldown : MonoBehaviour
{
    private Gun gun;
    private GunAudio gunAudio;
    [SerializeField] private GunStats gunStats;

    private float timeLastShot = -5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gun = GetComponent<Gun>();
        gunAudio = GetComponent<GunAudio>();
    }

    public void AttemptShoot()
    {
        if(timeLastShot + gunStats.attackDelay < Time.time)
        {
            timeLastShot = Time.time;
            gun.Shoot();
            gunAudio.ShootAudio();
        }
        
    }
}
