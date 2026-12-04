using UnityEngine;

public class HammerIdleState : HammerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        hammerBrain.hammerSwing.ReturnToIdle();
    }
}