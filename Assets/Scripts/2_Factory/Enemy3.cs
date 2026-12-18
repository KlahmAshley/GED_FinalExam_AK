using UnityEngine;

public class Enemy3 : MonoBehaviour, IEnemy
{

    private float EnemyPointWorth = 30f;
    public float GivenPoints(float PlayerPoints)
    {
        float UpdatedPoints = PlayerPoints + EnemyPointWorth;
        return UpdatedPoints;
    }
}
