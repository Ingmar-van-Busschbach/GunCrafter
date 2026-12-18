using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class DamageDealer : MonoBehaviour
{
    private float damage;
    private float explosionRadius;
    public void Init(float damage, float explosionRadius)
    {
        this.damage = damage;
        this.explosionRadius = explosionRadius;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(explosionRadius > 0)
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
            foreach(Collider collider in colliders)
            {
                if (collider.gameObject.TryGetComponent<IDamageAble>(out IDamageAble iDamageAble))
                {
                    iDamageAble.ApplyDamage(damage);
                }
            }
        }
        else
        {
            if (collision.gameObject.TryGetComponent<IDamageAble>(out IDamageAble iDamageAble))
            {
                iDamageAble.ApplyDamage(damage);
            }
        }
        Destroy(gameObject);
    }
}
