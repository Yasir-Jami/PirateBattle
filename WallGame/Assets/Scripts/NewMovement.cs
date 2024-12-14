using TouchScript.Gestures.TransformGestures;
using System.Collections;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine;


public class NewMovement : MonoBehaviour
{

    [Header("Movement Settings")]
    public float moveSpeed = 5f; // Speed at which the object moves
    private Vector3 targetPosition; // The position we want the ship to move to
    private TransformGesture transformGesture; // Gesture component that handles drag input
    private bool isDragging = false; // Flag to indicate if the object is being dragged
    private bool moveToTarget = false; // Flag for when the object should start moving
    private Plane movementPlane; // The plane for the object to move on
    private LineRenderer lineRenderer; // This is the line to show the drag
    public Player playerShip;
    private Rigidbody rb;
    private int weightModifier = 200;

    
    [Header("Crosshair Settings")]
    public GameObject crosshairPrefab; // Prefab for the crosshair
    private GameObject crosshairInstance;
    public float crosshairHeightOffset = 4.0f;

    private void Start()
    {
        targetPosition = transform.position; //set start position so it doesnt move automatically 
        rb = playerShip.GetComponent<Rigidbody>(); // Player rigidbody alias

         
    
        // Instantiate the crosshair prefab
        if (crosshairPrefab != null)
        {
            crosshairInstance = Instantiate(crosshairPrefab, transform.position, Quaternion.identity);
            crosshairInstance.SetActive(false); // Initially hidden
        }

        // Create the movement plane
        movementPlane = new Plane(Vector3.up, transform.position);
    }
    private void OnEnable()
    {
        transformGesture = GetComponent<TransformGesture>(); //detect the drag gesture
        transformGesture.TransformStarted += OnDragStart; //when drag starts 
        transformGesture.TransformCompleted += OnDragEnd; //drag has ended

    }

    private void OnDisable()
    {
        transformGesture.TransformStarted -= OnDragStart;
        transformGesture.TransformCompleted -= OnDragEnd;
    }



    private void OnDragStart(object sender, System.EventArgs e)
    {

        isDragging = true;
        moveToTarget = false; //stop any previous movement, so you can change direction even during move


        // Activate and position the crosshair
        if (crosshairInstance != null)
        {
            crosshairInstance.SetActive(true);
            Vector3 adjustedPosition = transform.position;
            crosshairInstance.transform.rotation = Quaternion.Euler(-90, 0, 0);
            adjustedPosition.y = movementPlane.normal.y * crosshairHeightOffset; // Lock height
            crosshairInstance.transform.position = adjustedPosition;
        }

    }

    private void DragCrosshair()
    {
        if (crosshairInstance != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(transformGesture.ScreenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Vector3 adjustedPosition = hit.point;
                adjustedPosition.y = movementPlane.normal.y * crosshairHeightOffset; // Lock height
                crosshairInstance.transform.position = adjustedPosition;
            }
        }
    }

    private void OnDragEnd(object sender, System.EventArgs e)
    {
        /*get the release position, ray is invisble line from camera to screen position
        where the drag is happening, get the screen position then convert into ray*/
        Ray ray = Camera.main.ScreenPointToRay(transformGesture.ScreenPosition);
        if (movementPlane.Raycast(ray, out float distance)) // Check if ray hits movement plane
        {
            targetPosition = ray.GetPoint(distance); // Set target position from the ray intersection point
            targetPosition.y = movementPlane.normal.y * crosshairHeightOffset; // Lock height
            moveToTarget = true; // Start moving to the target

            if (crosshairInstance != null)
            {
                Vector3 adjustedPosition = targetPosition;
                adjustedPosition.y = movementPlane.normal.y * crosshairHeightOffset; // Lock height
                crosshairInstance.transform.position = adjustedPosition;
                crosshairInstance.transform.rotation = Quaternion.Euler(-90, 0, 0);
            }
        }

        isDragging = false; // End dragging state
    }

    public void StopShipOnCrosshairTouch()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Ray ray = Camera.main.ScreenPointToRay(touch.position);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider != null && hit.collider.CompareTag("Crosshair"))
                {
                    if (touch.phase == TouchPhase.Began)
                    {
                        stopShip(rb); // Stop the ship
                        isDragging = true; // Enable dragging
                    }
                }
            }
        }
    }

    public void stopShip(Rigidbody rb)
    {
        rb.velocity = Vector3.zero; // Reset the velocity
        moveToTarget = false;       // Disable movement flag
    }

    private void FixedUpdate()
    {
        if (transformGesture != null && transformGesture.State == TouchScript.Gestures.Gesture.GestureState.Changed)
        {
            if (isDragging)
            {
                DragCrosshair();
            }
            else
            {
                StopShipOnCrosshairTouch();
            }
        }

        MoveShip();
    }

    private void MoveShip()
    {
        if (moveToTarget && !isDragging)
        {
            Vector3 moveTarget = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            Vector3 direction = (moveTarget - transform.position).normalized;

            float distance = Vector3.Distance(transform.position, moveTarget);

            if (distance > 1.0f) // Continue moving if not close to the target
            {
                Vector3 newPosition = Vector3.MoveTowards(transform.position, moveTarget, moveSpeed * Time.deltaTime);
                transform.position = newPosition;

                // Smoothly rotate to face the target
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10 * Time.deltaTime);
                }
            }
            else
            {
                moveToTarget = false; // Stop moving when close to the target
                if (crosshairInstance != null)
                {
                    crosshairInstance.SetActive(false); // Hide the crosshair
                }
            }
        }

    }
}
