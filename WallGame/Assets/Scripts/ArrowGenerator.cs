using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class ArrowGenerator : MonoBehaviour
{
    public float stemLength;
    public float stemWidth;
    public float tipLength;
    public float tipWidth;

    [System.NonSerialized]
    public List<Vector3> verticesList;
    [System.NonSerialized]
    public List<int> trianglesList;

    private Mesh mesh;
    private bool needsUpdate = true; // Flag to indicate when the mesh needs updating

    void Start()
    {
        // Ensure Mesh Renderer has a material
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        // Initial arrow generation
        GenerateArrow();
    }

    void Update()
    {
        // Only regenerate the arrow mesh if flagged for an update
        if (needsUpdate)
        {
            GenerateArrow();
            needsUpdate = false; // Reset the flag
        }
    }

    // Arrow is generated starting at Vector3.zero
    // Arrow is generated facing right, towards radian 0
    private void GenerateArrow()
    {
        // Setup
        verticesList = new List<Vector3>();
        trianglesList = new List<int>();

        // Stem setup
        Vector3 stemOrigin = Vector3.zero;
        float stemHalfWidth = stemWidth / 2f;

        // Stem points
        verticesList.Add(stemOrigin + (stemHalfWidth * Vector3.down));
        verticesList.Add(stemOrigin + (stemHalfWidth * Vector3.up));
        verticesList.Add(verticesList[0] + (stemLength * Vector3.right));
        verticesList.Add(verticesList[1] + (stemLength * Vector3.right));

        // Stem triangles
        trianglesList.Add(0);
        trianglesList.Add(1);
        trianglesList.Add(3);
        trianglesList.Add(0);
        trianglesList.Add(3);
        trianglesList.Add(2);

        // Tip setup
        Vector3 tipOrigin = stemLength * Vector3.right;
        float tipHalfWidth = tipWidth / 2f;

        // Tip points
        verticesList.Add(tipOrigin + (tipHalfWidth * Vector3.up));
        verticesList.Add(tipOrigin + (tipHalfWidth * Vector3.down));
        verticesList.Add(tipOrigin + (tipLength * Vector3.right));

        // Tip triangle
        trianglesList.Add(4);
        trianglesList.Add(6);
        trianglesList.Add(5);

        // Assign lists to the mesh
        mesh.Clear();
        mesh.vertices = verticesList.ToArray();
        mesh.triangles = trianglesList.ToArray();
        mesh.RecalculateNormals(); // Optional: ensures lighting calculations are correct
    }

    // Method to update arrow dimensions and flag for regeneration
    public void SetArrowDimensions(float newStemLength, float newStemWidth, float newTipLength, float newTipWidth)
    {
        stemLength = newStemLength;
        stemWidth = newStemWidth;
        tipLength = newTipLength;
        tipWidth = newTipWidth;
        needsUpdate = true; // Flag for update
    }
}

