using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class FactoryManager : Subject
{
    private EnemyFactory enemyFactory;

    public TMP_Text Counter;
    public float CurrentPoints;

    private Subscriber1 Subscriber1;
    private Subscriber2 Subscriber2;
    List<string> Achievements = new List<string>();


    public bool IsObservedEventOn
    {
        get; private set;
    }

    private bool IsObserveEvent;

    private void Start()
    {
        CurrentPoints = 0f;
        Counter.text = CurrentPoints.ToString();
        StartObservation();
    }

    public void TriggerNotify()
    {
        NotifyObservers();

        if (CurrentPoints >= 50)
        {
            Detach(Subscriber1);
        }
        if (CurrentPoints >= 100)
        {
            Detach(Subscriber2);
        }
    }
  

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy1"))
        {
            enemyFactory = new EnemyFactory1();
            IEnemy enemy = enemyFactory.ChangePoints(CurrentPoints);
            CurrentPoints = enemy.GivenPoints(CurrentPoints);

            Debug.Log(CurrentPoints);

        }
        else if (collision.CompareTag("Enemy2"))
        {
            enemyFactory = new EnemyFactory2();
            IEnemy enemy = enemyFactory.ChangePoints(CurrentPoints);
            CurrentPoints = enemy.GivenPoints(CurrentPoints);

            Debug.Log(CurrentPoints);

        }
        else if (collision.CompareTag("Enemy3"))
        {
            enemyFactory = new EnemyFactory3();
            IEnemy enemy = enemyFactory.ChangePoints(CurrentPoints);
            CurrentPoints = enemy.GivenPoints(CurrentPoints);

            Debug.Log(CurrentPoints);

        }

        Counter.text = CurrentPoints.ToString();
    }

    private void StartObservation()
    {
        IsObserveEvent = true;

        Subscriber1 = FindObjectOfType<Subscriber1>();
        Attach(Subscriber1);

        Subscriber2 = FindObjectOfType<Subscriber2>();
        Attach(Subscriber2);
    }

    public void ToggleReact()
    {
        if (IsObservedEventOn)
        {
            IsObservedEventOn = !IsObservedEventOn;
        }
        NotifyObservers();
    }

}


