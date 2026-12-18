using UnityEngine;

public class Subscriber1 : Observer
{
    private SImpelPoints OC;
    private bool IsObservedEventOn;

    public GameObject p; 


    private void Start()
    {
        OC = FindObjectOfType<SImpelPoints>();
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
