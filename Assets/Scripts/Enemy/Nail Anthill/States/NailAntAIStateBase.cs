using System.Collections;
using Anthill.AI;
using UnityEngine;

public class NailAntAIStateBase : AntAIState
{
    public NailAntAIBrain brain;

    public override void Create(GameObject aGameObject)
    {
        base.Create(aGameObject);
        brain = aGameObject.GetComponentInParent<NailAntAIBrain>();
    }

}