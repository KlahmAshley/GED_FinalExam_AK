using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

public class FactoryManager : Singleton<FactoryManager>
{
    private EnemyFactory enemyFactory;

    public float CurrentPoints;
    //   public UI Text for laterz 

    private void Start()
    {
        
    }


    private void Update()
    {
      
}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy1"))
        {
            enemyFactory = new EnemyFactory1();
            IEnemy enemy = enemyFactory.ChangePoints(CurrentPoints);
            CurrentPoints = enemy.GivenPoints(CurrentPoints);

            Debug.Log(CurrentPoints);

        }
        else if (collision.CompareTag("Enemy2"))
        {
            enemyFactory = new EnemyFactory2();
            IEnemy enemy = enemyFactory.ChangePoints(CurrentPoints);
            CurrentPoints = enemy.GivenPoints(CurrentPoints);

            Debug.Log(CurrentPoints);

        }
        else if (collision.CompareTag("Enemy3"))
        {
            enemyFactory = new EnemyFactory3();
            IEnemy enemy = enemyFactory.ChangePoints(CurrentPoints);
            CurrentPoints = enemy.GivenPoints(CurrentPoints);

            Debug.Log(CurrentPoints);

        }
    }


}


