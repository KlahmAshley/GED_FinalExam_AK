using UnityEngine;

public class Subscriber1 : Observer
{
    private FactoryManager OC;
    private bool IsObservedEventOn;



    private void Start()
    {
        OC = FindObjectOfType<FactoryManager>();
    }
    private void Update()
    {
        if (IsObservedEventOn)
        {
            IsObservedEventOn = false;

        }

        if (OC.CurrentPoints >= 50)
        {

            IsObservedEventOn = false;

        }

    }
    
 
    public override void Notify(Subject subject)
    {
 
        if (OC && OC.CurrentPoints >= 50)
        {
            IsObservedEventOn = true;
        }

    }


}
