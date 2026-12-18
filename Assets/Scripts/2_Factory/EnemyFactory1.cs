using UnityEngine;

public class EnemyFactory1 : EnemyFactory
{
   public override IEnemy ChangePoints(float PlayerPoints)
    {
        var p = new Enemy1();
        p.GivenPoints(PlayerPoints);
        return p;
    }
}
