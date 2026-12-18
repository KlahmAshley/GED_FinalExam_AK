using System;
using System.Collections;
using UnityEngine;

//CODE FROM LECTURE

public abstract class Subject : MonoBehaviour
{
    //AK BOILERPLATE 

    //IF using for enemy you can directly make enemy the Observer or anything else for that matter just include theee the observer method Notify !!
    private readonly
    ArrayList _observers = new ArrayList();
    protected void Attach(Observer observer)
    {
        _observers.Add(observer);
    }
    public void Detach(Observer observer)
    {
        _observers.Remove(observer);
    }
    protected void NotifyObservers()
    {
        foreach (Observer observer in _observers)
        {
            observer.Notify(this);
        }
    }
}

