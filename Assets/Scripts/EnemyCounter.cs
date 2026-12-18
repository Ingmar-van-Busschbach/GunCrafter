using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyCounter : MonoBehaviour
{

    [SerializeField] private List<Health> enemies = new();
    public UnityEvent onAllEnemiesDied;

    public void AddEnemy(Health health)
    {

        enemies.Add(health);
    }
    public void RemoveEnemy(Health health)
    {
        enemies.Remove(health);
        if(enemies.Count <= 0)
        {
            onAllEnemiesDied?.Invoke();
        }
    }
}
