using System.Collections.Generic;
using UnityEngine;

public class EnemySensor : MonoBehaviour
{
    private Mesh mesh;

    public float distance = 10f;
    public float angle = 45f; //a half of total angle
    public Color meshColor = Color.red;
    public int segments = 20;
    [Tooltip("Huong nhin. EnemyController cap nhat khi enemy quay mat.")]
    public bool facingRight = false;

    [Header("Scan")]
    public LayerMask layers;
    private int count;
    private Collider2D[] colliders = new Collider2D[20];
    public float scanTimer = 0f;
    public float scanFrequency = 10f;
    public List<GameObject> objects = new List<GameObject>();

    [Header("Target")]
    [Tooltip("So giay van nho Player sau khi mat dau (ra khoi tam nhin).")]
    public float memoryTime = 1.5f;
    private Transform lastTarget;
    private float lastSeenTime = float.NegativeInfinity;

    public Vector2 Forward => facingRight ? Vector2.right : Vector2.left;

    // Player dang thay, hoac vua thay trong memoryTime giay.
    public Transform Target => lastTarget != null && Time.time - lastSeenTime <= memoryTime ? lastTarget : null;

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

    // Mesh hinh quat huong sang phai; khi nhin sang trai thi xoay 180 do luc ve.
    Mesh CreateMesh()
    {
        Mesh newMesh = new Mesh();

        int vertexCount = segments + 2;
        int triangleCount = segments * 3;

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[triangleCount];

        vertices[0] = Vector3.zero;

        float currentAngle = -angle;
        float deltaAngle = (angle * 2f) / segments;

        for (int i = 0; i <= segments; i++)
        {
            vertices[i + 1] = Quaternion.Euler(0f, 0f, currentAngle) * Vector3.right * distance;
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
        Quaternion facing = facingRight ? Quaternion.identity : Quaternion.Euler(0f, 0f, 180f);
        Gizmos.color = meshColor;
        Gizmos.DrawMesh(mesh, transform.position, transform.rotation * facing);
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

        objects.Clear();
        Vector2 forward = Forward;
        for (int i = 0; i < count; i++)
        {
            GameObject obj = colliders[i].gameObject;
            if (obj == gameObject)
                continue;

            // chi giu doi tuong nam trong goc nhin
            Vector2 dir = obj.transform.position - transform.position;
            if (Vector2.Angle(forward, dir) > angle)
                continue;

            if (objects.Contains(obj) == false)
            {
                objects.Add(obj);
            }
        }

        foreach (GameObject obj in objects)
        {
            if (obj.CompareTag("Player"))
            {
                lastTarget = obj.transform;
                lastSeenTime = Time.time;
                break;
            }
        }
    }
}
