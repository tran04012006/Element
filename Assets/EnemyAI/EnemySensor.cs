using UnityEngine;

public class EnemySensor : MonoBehaviour
{
    private Mesh mesh;

    public float distance = 10f;
    public float angle = 45f; //a half of total angle
    public Color meshColor = Color.red;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Mesh CreateMedge()
    {
        Mesh newMesh = new Mesh();

        Vector3[] vertices = new Vector3[3];
        int[] triangles = new int[3];

        Vector3 origin = Vector3.zero;
        Vector3 lower = Quaternion.Euler(0f, 0f, -angle)  * Vector3.right * distance;
        Vector3 upper = Quaternion.Euler(0f, 0f, angle)  * Vector3.right * distance;

        vertices[0] = origin;
        vertices[1] = lower;
        vertices[2] = upper;

        triangles[0] = 0;
        triangles[1] = 2;
        triangles[2]= 1;

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        return mesh;
    }

    private void OawGizmos()
    {
        if (mesh == null)
        {
            mesh = CreateMedge();
        }

        Gizmos.color = meshColor;
        Gizmos.DrawMesh(mesh, transform.position, transform.rotation);
    }
}
