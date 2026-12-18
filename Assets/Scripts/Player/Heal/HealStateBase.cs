using UnityEngine;

public class HealStateBase : MonoBehaviour
{
    public HealBrain healBrain;

    public virtual void OnEnable()
    {
        healBrain = GetComponentInParent<HealBrain>();
    }
}