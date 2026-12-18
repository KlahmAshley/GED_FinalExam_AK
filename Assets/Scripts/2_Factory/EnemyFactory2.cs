using UnityEngine;

public class EnemyFactory2 : EnemyFactory
{
    public override IEnemy ChangePoints(float PlayerPoints)
    {
        var p = new Enemy2();
        p.GivenPoints(PlayerPoints);
        return p;
    }
}
