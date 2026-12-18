using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SImpelPoints : Subject
{
    private Subscriber1 Subscriber1;
    private Subscriber2 Subscriber2;
    List<string> Achievements = new List<string>();

    public TMP_Text Counter;
    public float CurrentPoints;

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
    private void StartObservation()
    {
        IsObserveEvent = true;

        Subscriber1 = FindObjectOfType<Subscriber1>();
        Attach(Subscriber1);

        Subscriber2 = FindObjectOfType<Subscriber2>();
        Attach(Subscriber2);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy1"))
        {

            CurrentPoints = CurrentPoints + 10;
            Counter.text = CurrentPoints.ToString();

        }
        else if (collision.CompareTag("Enemy2"))
        {
            CurrentPoints = CurrentPoints + 20;
            Counter.text = CurrentPoints.ToString();

        }
        else if (collision.CompareTag("Enemy3"))
        {
            CurrentPoints = CurrentPoints + 30;
            Counter.text = CurrentPoints.ToString();

        }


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

