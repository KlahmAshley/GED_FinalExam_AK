using UnityEngine;

public class Enemy1 : MonoBehaviour, IEnemy
{
    private FactoryManager factoryManager;
    private float EnemyPointWorth = 10f;
    public GameObject enemy;

    public void SpawnEnemy(GameObject enemy)
    {
        Instantiate(enemy, Vector3.zero, Quaternion.identity);
    }

    public float GivenPoints(float PlayerPoints)
    {
        float UpdatedPoints = PlayerPoints + EnemyPointWorth;
        return UpdatedPoints;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            GivenPoints(factoryManager.CurrentPoints);
        }

    }
}
