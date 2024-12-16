using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TouchScript.Gestures.TransformGestures;
using TouchScript.Hit;


public class Movement : MonoBehaviour
{
    private TransformGesture transformGesture;
    private bool isDragging = false; // Flag to indicate if the object is being dragged
    private bool moveToTarget = false; // Flag for when the object should start moving
    //private Rigidbody rb;
    private Vector3 targetPosition;
    public Player playerShip;

    public NavMeshAgent navAgent;
    public float stoppingDistance = 15.0f;
    public Renderer sailRenderer;
    
    
    [Header("Crosshair Settings")]
    public GameObject crosshairPrefab; // Prefab for the crosshair
    private GameObject crosshairInstance;
    public float crosshairHeightOffset = 4.0f;
    private Plane movementPlane; // The plane for the object to move on

    void Start()
    {
        //rb = playerShip.GetComponent<Rigidbody>();
        navAgent = GetComponent<NavMeshAgent> ();
        navAgent.speed = 70.0f;
        navAgent.acceleration = 55.0f;
        navAgent.stoppingDistance = stoppingDistance;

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

        // ensure the agent is stopped when disabled
        if (navAgent != null || navAgent.isOnNavMesh)
        {
            navAgent.isStopped = true;
            navAgent.ResetPath();
        }
    }

    private void OnDragStart(object sender, System.EventArgs e)
    {

        isDragging = true;
        moveToTarget = false; //stop any previous movement, so you can change direction even during move
        navAgent.isStopped = true;
        navAgent.ResetPath();
        
        // Show and position the crosshair at the ship's current position
        if (crosshairInstance != null)
        {
            crosshairInstance.SetActive(true);
            Vector3 adjustedPosition = transform.position;
            crosshairInstance.transform.rotation = Quaternion.Euler(-90, 0, 0);
            adjustedPosition.y = movementPlane.normal.y * crosshairHeightOffset; // Lock height
            crosshairInstance.transform.position = adjustedPosition;

            
                if (sailRenderer != null)
                {
                    // Get the current material on the Sails
                    Material currentMaterial = sailRenderer.material;
                    
                    // Pass the material to the crosshair's script
                    CrosshairScript crosshairScript = crosshairInstance.GetComponent<CrosshairScript>();
                    if (crosshairScript != null)
                    {
                        crosshairScript.SetMaterial(currentMaterial);
                    }
                    else
                    {
                        Debug.LogWarning("Crosshair instance does not have a CrosshairScript component.");
                    }
                }
                else
                {
                    Debug.LogWarning("No Renderer found on the 'Sails' child object.");
                }
            }

    }

    private void OnDragEnd(object sender, System.EventArgs e)
    {
        isDragging = false; 
        Ray ray = Camera.main.ScreenPointToRay(transformGesture.ScreenPosition);
        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo, Mathf.Infinity))
        {
            // Check if the hit object is Terrain (using a tag or layer check)
            if (hitInfo.collider.CompareTag("Terrain")) 
            {
                //Debug.Log("Crosshair dropped on terrain. Path not allowed.");
                stopShip();
                crosshairInstance.SetActive(false);
                return; // Exit method to prevent path movement
            }
            // If you're unsure the hit point is on a NavMesh, you can sample:
            NavMeshHit navHit;
            
            if (NavMesh.SamplePosition(hitInfo.point, out navHit, 50.0f, NavMesh.AllAreas))
            {
                //Debug.Log($"NavMeshHit Position: {navHit.position}, Distance: {navHit.distance}, Hit: {navHit.hit}");
                navAgent.isStopped = false;
                navAgent.destination = navHit.position;
                moveToTarget = true;
                
                // Move the crosshair to the final target position
                if (crosshairInstance != null)
                {
                    Vector3 adjustedPosition = navHit.position;
                    adjustedPosition.y += crosshairHeightOffset; 
                    crosshairInstance.transform.position = adjustedPosition;
                    crosshairInstance.transform.rotation = Quaternion.Euler(-90, 0, 0);
                }
            }
        }

        if (movementPlane.Raycast(ray, out float distance)) // Check if ray hits movement plane
        {
            targetPosition = ray.GetPoint(distance); // Set target position from the ray intersection point
            targetPosition.y = movementPlane.normal.y * crosshairHeightOffset; // Lock height

            if (crosshairInstance != null)
            {
                Vector3 adjustedPosition = targetPosition;
                adjustedPosition.y = movementPlane.normal.y * crosshairHeightOffset; // Lock height
                crosshairInstance.transform.position = adjustedPosition;
                crosshairInstance.transform.rotation = Quaternion.Euler(-90, 0, 0);
            }
        }
        
    }

    public void stopShip()
    {
        // Stop the NavMeshAgent
        if (navAgent != null || navAgent.isOnNavMesh)
        {
            navAgent.isStopped = true;
            navAgent.ResetPath();
        }

        if (crosshairInstance != null)
            {
                if (isDragging == false)
                {
                    crosshairInstance.SetActive(false);
                }
            }
        
        // Disable movement
        moveToTarget = false;       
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


    void Update()
    {
        if (transformGesture != null && transformGesture.State == TouchScript.Gestures.Gesture.GestureState.Changed)
        {
            if (isDragging)
            {
                DragCrosshair();
                // Calculate the direction to the crosshair
                Vector3 direction = (crosshairInstance.transform.position - transform.position).normalized;

                // Smoothly rotate the ship to face the crosshair
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
                }
            }
            
        }
        // If we are moving to the target, check if we have arrived
        if (moveToTarget && !isDragging && !navAgent.pathPending && navAgent.remainingDistance <= stoppingDistance)
        {
            stopShip();
        }
    
    }

    public void destroyMarker()
    {
        crosshairInstance.SetActive(false);
    }
}
