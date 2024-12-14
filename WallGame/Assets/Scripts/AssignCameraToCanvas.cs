using UnityEngine;

public class AssignCameraToCanvas : MonoBehaviour
{
    public Canvas canvas; // Reference to the Canvas component

    void Start()
    {
        if (canvas == null)
        {
            canvas = GetComponentInChildren<Canvas>();
        }

        if (canvas != null)
        {
            //Debug.Log("Canvas found: " + canvas.name);
            if (canvas.renderMode == RenderMode.WorldSpace)
            {
                Camera mainCamera = Camera.main;
                if (mainCamera != null)
                {
                    canvas.worldCamera = mainCamera;
                    //Debug.Log("Assigned camera: " + mainCamera.name);
                }
                else
                {
                    Debug.LogError("No Main Camera found in the scene. Ensure a camera is tagged 'MainCamera'.");
                }
            }
            else
            {
                Debug.LogWarning("Canvas render mode is not World Space.");
            }
        }
        else
        {
            Debug.LogError("Canvas not found on the GameObject or its children.");
        }
    }
}
