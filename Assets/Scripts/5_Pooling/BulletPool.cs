using Mono.Cecil.Cil;
using NUnit.Framework;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Pool;

public class BulletPool : MonoBehaviour
{
    //CODE FROM LECTURE AND IS PARTIALLY FROM : https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/pool/objectpool1

    public GameObject bullet;
    public Transform playerT;
    public Vector2 movementDir;
    PlayerShooting player;

    public IObjectPool<Bullets> bulletPool
    {
        get
        {
            if (bulletpool == null)
            {
                bulletpool =
                new ObjectPool<Bullets>(
                          CreatedBullet,
                         OnTakeFromPool,
                       OnReturnedToPool,
                    OnDestroyPoolObject,
                                   true,
                    defaultCapacity: 8,
                            maxSize: 8
                        );
            }
            return bulletpool;
        }
    }
    private IObjectPool<Bullets> bulletpool;



    private void Awake()
    {
          player = GetComponent<PlayerShooting>();  
    }
    private Bullets CreatedBullet()
    {
        GameObject p = Instantiate(bullet, playerT.position, Quaternion.identity);
        //p.transform.localScale = Vector3.one;

        Bullets h = p.GetComponent<Bullets>();
 

        p.name = "Bullet";
        h.Pool = bulletpool;

        return h;

    }
    private void OnReturnedToPool(Bullets p) //On Release
    {
        p.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(Bullets p)
    {
        Destroy(p.gameObject);
    }

    private void OnTakeFromPool(Bullets p) //On Get
    {
        p.gameObject.SetActive(true);
        p.transform.position = playerT.position;
    }

    public Bullets SpawnBullet(float velocity)
    {
        Bullets h = bulletPool.Get();
        Rigidbody2D bulletRB = h.GetComponent<Rigidbody2D>();
        bulletRB.linearVelocity = (movementDir * velocity);
        return h;

    }

}
