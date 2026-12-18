using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : Singleton<PlayerShooting>
{
    public Queue<Bullets> bulletQueue = new Queue<Bullets>();
    public GameObject bullet; 
    private BulletPool pool;

    public float BulletSpeed = 3f;


    private void Awake()
    {
        pool = GetComponent<BulletPool>();

    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BulletSpawn();
   
            StartCoroutine(DespawnBullet(3f));
        }
    }

 
    public void BulletSpawn()
    {
        if (bulletQueue.Count < 8)
        {
                Bullets queue = pool.SpawnBullet(BulletSpeed); 
                bulletQueue.Enqueue(queue);
        }
    }


    public void BulletDespawn()
    {
        if (bulletQueue.Count <= 8 && bulletQueue.Count > 0)
        {
                Bullets removed = bulletQueue.Dequeue();
                removed.ReturnToPool(); 
        }
    }

    private IEnumerator DespawnBullet(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        BulletDespawn();

    }


    }
