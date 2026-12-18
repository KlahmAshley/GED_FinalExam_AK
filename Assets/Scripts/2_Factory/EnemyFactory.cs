using UnityEngine;

public abstract class EnemyFactory
{
    public abstract IEnemy ChangePoints(float PlayerPoints);
}
