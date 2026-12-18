using UnityEngine;

public class Enemy1 : MonoBehaviour, IEnemy
{

    private float EnemyPointWorth = 10f; 
    public float GivenPoints(float PlayerPoints)
    {
        float UpdatedPoints = PlayerPoints + EnemyPointWorth;
        return UpdatedPoints;
    }
}
