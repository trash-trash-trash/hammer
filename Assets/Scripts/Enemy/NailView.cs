using System;
using UnityEngine;

public class NailView : MonoBehaviour
{
    public NailAntAIBrain brain;

    public DOTWEENJumpAnimation jumpAnimation;

    private void Awake()
    {
        brain.AnnounceJump += PlayJump;
    }

    private void PlayJump(DOTWEENJump newJump)
    {
        switch (newJump)
        {
            case DOTWEENJump.Stop:
                jumpAnimation.StopAnimation();
                break;
            case DOTWEENJump.JumpOnce:
                jumpAnimation.PlayJumpOnce();
                break;
            case DOTWEENJump.JumpRepeat:
                jumpAnimation.PlayJumpLoop();
                break;
            case DOTWEENJump.StartJump:
                jumpAnimation.StartJump();
                break;
            case DOTWEENJump.EndJump:
                jumpAnimation.LandJump();
                break;
        }
        Debug.Log(newJump);
    }

    private void OnDestroy()
    {
        brain.AnnounceJump -= PlayJump;
    }
}