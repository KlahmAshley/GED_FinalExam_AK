using UnityEngine;

public class Enemy3 : MonoBehaviour, IEnemy
{

    private float EnemyPointWorth = 30f;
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
}
