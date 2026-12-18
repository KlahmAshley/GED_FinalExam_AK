using UnityEngine;

public class UiListener : MonoBehaviour
{
    private Subject OC;
    private bool IsObservedEventOn;
    public int Counter;



    private void Start()
    {
        Counter = 0;
        OC = FindObjectOfType<Subject>();
    }
    private void Update()
    {
        if (IsObservedEventOn)
        {
            Debug.Log("DO A FLIP (Command subscriebr1 Works!)");
            IsObservedEventOn = false;

        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            Counter++;

            Debug.Log(Counter);

            if (Counter == 10)
            {
                OC.TriggerNotify();
            }

        }
    }

    public override void Notify(Subject subject)
    {

        if (OC && Counter == 10)
        {
            IsObservedEventOn = true;
        }

    }

}
