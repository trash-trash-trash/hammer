using UnityEngine;
using System.Collections.Generic;

public class TurnOffMeshRendererOnPlay : MonoBehaviour
{
    public List<MeshRenderer> meshRenderers;

    void OnEnable()
    {
        foreach (MeshRenderer renderer in meshRenderers)
        {
            if (renderer != null)
                renderer.enabled = false;
        }
    }
}