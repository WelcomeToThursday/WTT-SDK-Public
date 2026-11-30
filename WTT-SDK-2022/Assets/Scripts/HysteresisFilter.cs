using UnityEngine;

public class HysteresisFilter : MonoBehaviour, global::IHysteresisFilter
{
    public HysteresisFilter()
    {
    }

    public AnimationCurve Forward;

    public AnimationCurve Backward;
	
}