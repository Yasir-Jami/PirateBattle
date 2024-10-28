using System.Collections;
using System.Collections.Generic;
using TouchScript.Gestures.TransformGestures;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private TransformGesture transformGesture;
    private Plane dragPlane;  // A plane for the dragging movement
    public float followSpeed = 5f; //speed for the boat
    private Vector3 targetPosition; //target position for the boat
    
    private void OnEnable()
    {
        // Set the initial target position to the current position to avoid unwanted movement
        targetPosition = transform.position;

        // Create a new drag plane based on the initial position of the object and its orientation
        dragPlane = new Plane(Vector3.up, transform.position);
        
        // Get the TransformGesture component and subscribe to the Transformed event
        transformGesture = GetComponent<TransformGesture>();
        transformGesture.Transformed += OnTransformed;
    }

    private void OnDisable()
    {
        // Unsubscribe from the Transformed event
        transformGesture.Transformed -= OnTransformed;
    }

    private void Update()
    {
        // Smoothly move the object toward the target position at the given speed
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }

    // Handle drag/move event using screen-to-world position
    private void OnTransformed(object sender, System.EventArgs e)
    {
        // We need to convert the touch positions from screen space to world space
        Ray ray = Camera.main.ScreenPointToRay(transformGesture.ScreenPosition);
        
        float distance;
        if (dragPlane.Raycast(ray, out distance))
        {
            // Set the new target position for the object to move towards
            targetPosition = ray.GetPoint(distance);
        }
    }
}
