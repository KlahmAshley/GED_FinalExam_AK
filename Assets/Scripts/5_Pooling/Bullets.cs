using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Bullets : MonoBehaviour
{
    private FactoryManager factoryManager;
    public IObjectPool<Bullets> Pool { get; set; }

    private EnemyFactory enemyFactory;
    public void ReturnToPool()
    {
        Pool.Release(this);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.gameObject.SetActive(false);
        gameObject.SetActive(false);

        if (collision.CompareTag("Enemy1"))
        {
            enemyFactory = new EnemyFactory1();
            IEnemy enemy = enemyFactory.ChangePoints(factoryManager.CurrentPoints);
            factoryManager.CurrentPoints = enemy.GivenPoints(factoryManager.CurrentPoints);

            Debug.Log(factoryManager.CurrentPoints);

        }
        else if (collision.CompareTag("Enemy2"))
        {
            enemyFactory = new EnemyFactory2();
            IEnemy enemy = enemyFactory.ChangePoints(factoryManager.CurrentPoints);
            factoryManager.CurrentPoints = enemy.GivenPoints(factoryManager.CurrentPoints);

            Debug.Log(factoryManager.CurrentPoints);

        }
        else if (collision.CompareTag("Enemy3"))
        {
            enemyFactory = new EnemyFactory3();
            IEnemy enemy = enemyFactory.ChangePoints(factoryManager.CurrentPoints);
            factoryManager.CurrentPoints = enemy.GivenPoints(factoryManager.CurrentPoints);

            Debug.Log(factoryManager.CurrentPoints);

        }
    }
}
