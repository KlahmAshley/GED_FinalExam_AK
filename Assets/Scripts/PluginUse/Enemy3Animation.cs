using UnityEngine;
using PrimeTween;
using Unity.VisualScripting;
using UnityEngine.Rendering;

public class Enemy3Animation : MonoBehaviour
{
    [SerializeField] Transform target;

    // Update is called once per frame
    private void Start()
    {
        Tween.Scale(target, startValue: 0.1f, endValue: 0.25f, duration: 1f, ease: Ease.InOutSine, cycles: -1, cycleMode: CycleMode.Yoyo);

    }
}
