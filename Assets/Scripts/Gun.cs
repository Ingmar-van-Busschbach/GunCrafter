using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private GunStats gunStats;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform barrel;
    public void Shoot()
    {
        int multishot = (int)Mathf.Floor(gunStats.multishot);
        float remainder = gunStats.multishot % 1.00f;
        if(Random.value < remainder)
        {
            multishot++;
        }
        for(int i = 0; i < multishot; i++)
        {
            float radius = Mathf.Tan(Mathf.Deg2Rad * gunStats.accuracy);
            Vector2 rndPosition = Random.insideUnitCircle * radius;
            Vector3 target = new Vector3(rndPosition.x, rndPosition.y, 1);
            Quaternion rndRotation = Quaternion.LookRotation(target, Vector3.up);
            Projectile projectile = Instantiate(projectilePrefab, barrel.position, barrel.rotation * rndRotation);
            projectile.Init(gunStats.velocity);
            DamageDealer damageDealer = projectile.gameObject.GetComponent<DamageDealer>();
            damageDealer.Init(gunStats.damage, gunStats.explosionRadius);
        }
    }
}
