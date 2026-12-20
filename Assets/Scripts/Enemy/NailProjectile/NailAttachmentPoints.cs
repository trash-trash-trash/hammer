using System.Collections.Generic;
using UnityEngine;

public class NailAttachmentPoints : MonoBehaviour
{
    [Header("Nail Attachment Points")]
    public List<Transform> attachmentPoints = new List<Transform>();

    [Header("Attached Nail")]
    public GameObject attachedNailPrefab;

    public void AttachNail()
    {
        List<MeshFilter> meshes = new List<MeshFilter>();

        foreach (Transform point in attachmentPoints)
        {
            if (point == null)
                continue;

            MeshFilter[] filters = point.GetComponentsInChildren<MeshFilter>();

            meshes.AddRange(filters);
        }

        if (meshes.Count == 0)
            return;

        List<TriangleData> triangles = new List<TriangleData>();

        float totalArea = 0f;

        foreach (MeshFilter meshFilter in meshes)
        {
            Mesh mesh = meshFilter.sharedMesh;

            if (mesh == null)
                continue;

            int[] indices = mesh.triangles;
            Vector3[] vertices = mesh.vertices;

            for (int i = 0; i < indices.Length; i += 3)
            {
                Vector3 a = meshFilter.transform.TransformPoint(vertices[indices[i]]);
                Vector3 b = meshFilter.transform.TransformPoint(vertices[indices[i + 1]]);
                Vector3 c = meshFilter.transform.TransformPoint(vertices[indices[i + 2]]);

                float area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;

                if (area <= 0f)
                    continue;

                triangles.Add(new TriangleData(a, b, c, area));

                totalArea += area;
            }
        }

        if (triangles.Count == 0)
            return;

        // Select a random triangle weighted by surface area.
        float randomArea = Random.Range(0f, totalArea);

        TriangleData selectedTriangle = triangles[0];

        foreach (TriangleData triangle in triangles)
        {
            randomArea -= triangle.area;

            if (randomArea <= 0f)
            {
                selectedTriangle = triangle;
                break;
            }
        }

        // Generate a random point inside the triangle.
        float r1 = Random.value;
        float r2 = Random.value;

        if (r1 + r2 > 1f)
        {
            r1 = 1f - r1;
            r2 = 1f - r2;
        }

        Vector3 position =
            selectedTriangle.a +
            r1 * (selectedTriangle.b - selectedTriangle.a) +
            r2 * (selectedTriangle.c - selectedTriangle.a);

        // Calculate surface normal.
        Vector3 normal = Vector3.Cross(
            selectedTriangle.b - selectedTriangle.a,
            selectedTriangle.c - selectedTriangle.a
        ).normalized;

        // Instantiate attached nail.
        Quaternion rotation = Quaternion.FromToRotation(
            new Vector3(Vector3.up.x-90, Vector3.up.y, Vector3.up.z),
            normal
        );

        Instantiate(
            attachedNailPrefab,
            position,
            rotation,
            transform
        );
    }

    private struct TriangleData
    {
        public Vector3 a;
        public Vector3 b;
        public Vector3 c;
        public float area;

        public TriangleData(Vector3 a, Vector3 b, Vector3 c, float area)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.area = area;
        }
    }
}