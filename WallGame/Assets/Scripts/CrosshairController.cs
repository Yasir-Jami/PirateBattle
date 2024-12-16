using UnityEngine;

public class CrosshairScript : MonoBehaviour
{
    public Renderer sphereRenderer; // Assign this in the Inspector to the child's Renderer

    public void SetMaterial(Material mat)
    {
        if (sphereRenderer != null && mat != null)
        {
            sphereRenderer.material = mat; // Directly set the material on the sphere's Renderer
        }
        else
        {
            Debug.LogWarning("Could not set material on the crosshair. Either sphereRenderer or material is null.");
        }
    }
}

