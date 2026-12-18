using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IDamageAble
{
    private float currentHealth;
    [SerializeField] private float maxHealth = 10;
    public UnityEvent<Health> onEnemyDeath;
    public UnityEvent<Health> onEnemySpawned;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        onEnemySpawned?.Invoke(this);
    }

    public void ApplyDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0)
        {
            onEnemyDeath?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
