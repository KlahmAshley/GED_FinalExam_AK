using UnityEngine;

public class EnemyFactory3 : EnemyFactory
{
    public override IEnemy ChangePoints(float PlayerPoints)
    {
        var p = new Enemy3();
        p.GivenPoints(PlayerPoints);
        return p;
    }
}
