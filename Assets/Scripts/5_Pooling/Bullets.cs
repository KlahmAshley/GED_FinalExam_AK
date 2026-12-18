using UnityEngine;
using UnityEngine.Pool;

public class Bullets : MonoBehaviour
{
    public IObjectPool<Bullets> Pool { get; set; }

    public void ReturnToPool()
    {
        Pool.Release(this);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
           collision.gameObject.SetActive(false);
            //HERE SHOULD BE CALLING THE POINTS THING TOO!!
            Debug.Log("Yo I died what!");
       }

    }   

}
