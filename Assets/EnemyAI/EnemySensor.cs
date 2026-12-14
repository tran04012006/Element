using System.Collections.Generic;
using UnityEngine;

public class EnemySensor : MonoBehaviour
{
    private Mesh mesh;

    public float distance = 10f;
    public float angle = 45f; //a half of total angle
    public Color meshColor = Color.red;
    public int segments = 20;

    [Header("Scan")]
    public LayerMask layers;
    private float count;
    private Collider2D[] colliders = new Collider2D[20];
    public float scanTimer = 0f;
    public float scanFrequency = 10f;
    public List<GameObject> objects = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        scanTimer -= Time.deltaTime;
        if (scanTimer <= 0f)
        {
            Scan();
            scanTimer = 1f / scanFrequency;
        }
    }

    private void OnValidate()
    {
        mesh = null;
    }

    Mesh CreateMesh()
    {

        Mesh newMesh = new Mesh();

        int vertexCount = segments + 2;
        int triangleCount = segments * 3;

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[triangleCount];

        Vector3 origin = Vector3.zero;

        vertices[0] = origin;

        float currentAngle = -angle;
        float deltaAngle = (angle * 2f) / segments;

        for (int i = 0; i <= segments; i++)
        {
            vertices[i + 1] = Quaternion.Euler(0f, 0f, currentAngle) * Vector3.left * distance;
            currentAngle += deltaAngle;
        }

        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 2;
            triangles[i * 3 + 2] = i + 1;
        }

        newMesh.vertices = vertices;
        newMesh.triangles = triangles;
        newMesh.RecalculateBounds();
        newMesh.RecalculateNormals();

        return newMesh;
    }

    private void OnDrawGizmos()
    {
        if (mesh == null)
        {
            mesh = CreateMesh();
        }
        Gizmos.color = meshColor;
        Gizmos.DrawMesh(mesh, transform.position, transform.rotation);
    }

    private void Scan()
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(layers);
        filter.useTriggers = true;
        count = Physics2D.OverlapCircle(
            transform.position,
            distance,
            filter,
            colliders);
        Debug.Log("count: " + count);
        objects.Clear();
        for (int i = 0; i < count; i++)
        {
            Collider2D tmp = colliders[i];
            GameObject obj = tmp.gameObject;
            if (obj == gameObject)
                continue;
            if (objects.Contains(obj) == false)
            {
                objects.Add(obj);
                Debug.Log("obj: " + obj);
            }
        }

    }
}
