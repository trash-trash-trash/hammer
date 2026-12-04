using System.Collections;
using UnityEngine;

public class HammerCooldownState : HammerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        hammerBrain.nextAttackQueued = false;
        hammerBrain.hammerSwing.CoolDown();
        StartCoroutine(Cooldown());
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(hammerBrain.hammerSwing.swingCooldown);

        if (hammerBrain.nextAttackQueued)
            hammerBrain.ChangeState(HammerState.PullBack);
        else
            hammerBrain.ChangeState(HammerState.Idle);
    }
}