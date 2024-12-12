using UnityEngine;
using TouchScript.Gestures.TransformGestures;
using System.Collections;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class MoveBackUp : MonoBehaviour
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
    
    [Header("Arrowhead Settings")]
    public GameObject arrowHeadPrefab; // Prefab for the arrowhead
    private GameObject arrowHeadInstance; 

    private void Start()
    {
        targetPosition = transform.position; //set start position so it doesnt move automatically 
        rb = playerShip.GetComponent<Rigidbody>(); // Player rigidbody alias

        //get or add the LineRenderer component (this will add the component even if it doesnt have one)
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        //configure the LineRenderer
        lineRenderer.positionCount = 2; //2 points start and end of line
        lineRenderer.startWidth = 2f;
        lineRenderer.endWidth = 2f;
        lineRenderer.enabled = false; //initially disable the line so it doesnt show up
    
        // Instantiate the arrowhead prefab
        if (arrowHeadPrefab != null)
        {
            arrowHeadInstance = Instantiate(arrowHeadPrefab, transform.position, Quaternion.identity);
            arrowHeadInstance.SetActive(false); // Initially hidden
            //Debug.Log("Arrowhead prefab instantiated.");
        }
    }
    private void OnEnable()
    {
        /*method for when object becomes active in the game
        Get the TransformGesture component and subscribe to events*/
        transformGesture = GetComponent<TransformGesture>(); //detect the drag gesture
        transformGesture.TransformStarted += HandleDragStart; //when drag starts 
        transformGesture.TransformCompleted += OnDragEnd; //drag has ended
        /*here we are creating the invisible plane the object is going to move on
        vector3.up tells the direction of the plane, this means horizontally parallel
        to the ground facing up, transform position is setting the plane to the object
        location*/
        movementPlane = new Plane(Vector3.up, transform.position);
    }

    private void OnDisable()
    {
        //unsubscribe from events to prevent memory leaks
        //resets it incase they were saved
        transformGesture.TransformStarted -= HandleDragStart;
        transformGesture.TransformCompleted -= OnDragEnd;
    }

    private void HandleDragStart(object sender, System.EventArgs e)
    {
        // Check if the pointer is over a UI element before allowing dragging
        if (IsTouchOverUI())
        {
            Debug.Log("Touch started on UI. Ignoring drag.");
            return; // Ignore drag start if touch is over a UI element
        }
        StartCoroutine(DelayedDragStart());
    }
    private IEnumerator DelayedDragStart()
    {
        yield return new WaitForSeconds(0.09f);
        OnDragStart();
    }

    private void OnDragStart()
    {
        
        
        //indicate drag has started
        //Debug.Log("Drag started");
        isDragging = true;
        moveToTarget = false; //stop any previous movement, so you can change direction even during move

        //enable the line and set its initial position
        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, transform.position); //start point of the line
            lineRenderer.SetPosition(1, transform.position); //end point initialized
        }

        // Activate and position the arrowhead
        if (arrowHeadInstance != null)
        {
            arrowHeadInstance.SetActive(true);
            arrowHeadInstance.transform.position = transform.position;
            Debug.Log("Arrowhead activated and positioned.");
        }

    }


    private void OnDragEnd(object sender, System.EventArgs e)
    {
        /*get the release position, ray is invisble line from camera to screen position
        where the drag is happening, get the screen position then convert into ray*/
        Ray ray = Camera.main.ScreenPointToRay(transformGesture.ScreenPosition);
        if (movementPlane.Raycast(ray, out float distance)) //check if ray hits movementplane get distance from camera to where the ray hits plane
        {
            targetPosition = ray.GetPoint(distance); //if ray interesect plane get the position of where it should go
        }
        //Debug.Log(distance);

        isDragging = false;
        moveToTarget = true;
        //Debug.Log("Drag ended");

        //Disable the line once dragging ends
        if (lineRenderer != null) lineRenderer.enabled = false;
        if (arrowHeadInstance != null) arrowHeadInstance.SetActive(false);
    }

    public void stopShip(Rigidbody rb)
    {
        rb.velocity = Vector3.zero; // Reset the velocity
        moveToTarget = false;       // Disable movement flag
    }

    private bool IsTouchOverUI()
    {
        if (Input.touchCount > 0) // Check if there's an active touch
        {
            Touch touch = Input.GetTouch(0); // Get the first touch
            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = touch.position
            };

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            // Check if any UI elements were hit
            if (results.Count > 0)
            {
                Debug.Log("Touch is over a UI element.");
                return true;
            }
        }

        return false; // No touch over UI
    }

    private void FixedUpdate()
    {
        //this is to constantly update the line and rotate the object
        if (isDragging)
        {
            if (IsTouchOverUI())
            {
                stopShip(rb);
                return;
            }

            stopShip(rb);
            
            //update the line's end position to follow the drag
            Ray ray = Camera.main.ScreenPointToRay(transformGesture.ScreenPosition);
            if (movementPlane.Raycast(ray, out float distance))
            {
                Vector3 dragPosition = ray.GetPoint(distance);
                lineRenderer.SetPosition(0, transform.position); //start point of the line
                lineRenderer.SetPosition(1, dragPosition); //end point following the drag
                // Place the bullseye at the end of the LineRenderer
                if (arrowHeadInstance != null)
                {
                    // Ensure the bullseye stays flat and aligned with the plane
                    Vector3 bullseyePosition = dragPosition;
                    bullseyePosition.y = transform.position.y + 2.0f; // Lock the Y position to the water's plane
                    arrowHeadInstance.transform.position = bullseyePosition;

                    // Reset rotation to keep it flat
                    arrowHeadInstance.transform.rotation = Quaternion.Euler(90, 0, 0); // Flat, facing upwards
                }

                //calculate the direction and rotate the object to face it
                Vector3 direction = (dragPosition - transform.position).normalized;
                if (direction != Vector3.zero) //ensure direction is valid
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction); //create rotation that faces drag
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10 * Time.deltaTime); //smooth rotation
                    
                }
            }
        }

        // Ship movement logic
        else if (moveToTarget && !isDragging)
        
        {
            if (arrowHeadInstance != null)
            {
                arrowHeadInstance.SetActive(false);
            }
            
            
            Vector3 moveTarget = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            Vector3 direction = (moveTarget - transform.position).normalized;

            float distance = Vector3.Distance(transform.position, moveTarget);

            if (distance > 1.0f)
            {
                Vector3 newPosition = Vector3.MoveTowards(transform.position, moveTarget, moveSpeed * Time.deltaTime);
                rb.MovePosition(newPosition);
                    //Debug.Log($"Current Position: {transform.position}, Target Position: {targetPosition}");
                    //Debug.Log($"Move To Target: {moveToTarget}, Velocity: {rb.velocity}");
            }
            
            else
            {
                stopShip(rb); // Stop when close to the target
            }

        }

    }
}
