using System.Collections.Generic;
using UnityEngine;

public class ObjectLinker : MonoBehaviour
{
    public List<GameObject> objects = new List<GameObject>();

    public LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void LateUpdate()
    {
        if (lineRenderer == null)
            return;

        lineRenderer.positionCount = objects.Count;

        for (int i = 0; i < objects.Count; i++)
        {
            if (objects[i] == null)
                continue;

            lineRenderer.SetPosition(i, objects[i].transform.position);
        }
    }
}