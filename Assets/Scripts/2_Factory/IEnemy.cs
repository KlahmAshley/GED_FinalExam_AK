using UnityEngine;

public interface IEnemy
{
    public void SpawnEnemy(GameObject enemy);
    public float GivenPoints(float PlayerPoints);
}
