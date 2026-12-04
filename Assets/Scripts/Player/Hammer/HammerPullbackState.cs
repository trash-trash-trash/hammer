using System.Collections;
using UnityEngine;

public class HammerPullbackState : HammerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        hammerBrain.hammerSwing.PullBack();
        StartCoroutine(ChangeToCharge());
    }
    
    //hammer brain should change back to idle during pullback
    //else, this waits pullBackDuration then changes to charge
    IEnumerator ChangeToCharge()
    {
        yield return new WaitForSeconds(hammerBrain.hammerSwing.pullBackDuration);
        hammerBrain.ChangeState(HammerState.Charge);
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }
}