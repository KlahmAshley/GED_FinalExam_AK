using UnityEngine;

public class Enemy2 : MonoBehaviour, IEnemy
{

    private float EnemyPointWorth = 20f;
    public float GivenPoints(float PlayerPoints)
    {
        float UpdatedPoints = PlayerPoints + EnemyPointWorth;
        return UpdatedPoints;
    }
}

