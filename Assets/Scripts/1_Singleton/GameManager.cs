using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : Singleton<GameManager>
// AK BOILERPLATE
{
    public GameObject Player;
    private int Points; 

    void Start()
    {
        Points = 0; 
        StartCoroutine(PointCount());
    }

    void Update()
    {
        CheckPlayerAlive();
        Debug.Log(Points);
    }

 
    private void CheckPlayerAlive()
    { 
        if (Player == null)
        {
            Debug.Log("Player is dead (Message from Singleton)");
        }
        else return; 
    }

   private IEnumerator PointCount()
    {
        while(true) 
        {
        Points = Points + 1; 
        yield return new WaitForSeconds(1f);
            }
    }


    void OnApplicationQuit()
    {
        if(Player == null)
        {
            Debug.Log(" Current Level Points:" + Points);

        }


        if (Player != null)
        {
            Debug.Log("Didnt die yay!!");
            Debug.Log(" Current Level Points:" + Points);
        }
    }
}
  