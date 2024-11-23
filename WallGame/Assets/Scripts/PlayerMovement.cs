using UnityEngine;
using TouchScript.Gestures.TransformGestures;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 0.5f; // Speed at which the object moves
    private Vector3 targetPosition; // The position we want the ship to move to
    private TransformGesture transformGesture; // Gesture component that handles drag input
    private bool isDragging = false; // Flag to indicate if the object is being dragged
    private bool moveToTarget = false; // Flag for when the object should start moving
    private Plane movementPlane; // The plane for the object to move on
    private LineRenderer lineRenderer; // This is the line to show the drag
    public Player playerShip;
    private Rigidbody rb;
    private int weightModifier = 200;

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
        lineRenderer.startWidth = 1f;
        lineRenderer.endWidth = 1f;
        lineRenderer.enabled = false; //initially disable the line so it doesnt show up
    }
    private void OnEnable()
    {
        /*method for when object becomes active in the game
        Get the TransformGesture component and subscribe to events*/
        transformGesture = GetComponent<TransformGesture>(); //detect the drag gesture
        transformGesture.TransformStarted += OnDragStart; //when drag starts 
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
        transformGesture.TransformStarted -= OnDragStart;
        transformGesture.TransformCompleted -= OnDragEnd;
    }

    private void OnDragStart(object sender, System.EventArgs e)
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
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }

    void stopShip(Rigidbody rb)
    {
        /*
        Vector3 newVelocity = Vector3.zero;
        rb.AddForce(newVelocity - rb.velocity, ForceMode.VelocityChange);
        */
        //UnityEngine.Debug.Log("Current velocity after slowing: " + rb.velocity);
        moveToTarget = false; //stop movement when target is reached
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "Bot" || collision.gameObject.tag == "Terrain")
        {
            stopShip(rb);
        }
    }

    //void timer();

    private void Update()
    {
        //this is to constantly update the line and rotate the object
        if (isDragging && lineRenderer != null)
        {
            stopShip(rb);
            
            //update the line's end position to follow the drag
            Ray ray = Camera.main.ScreenPointToRay(transformGesture.ScreenPosition);
            if (movementPlane.Raycast(ray, out float distance))
            {
                Vector3 dragPosition = ray.GetPoint(distance);
                lineRenderer.SetPosition(0, transform.position); //start point of the line
                lineRenderer.SetPosition(1, dragPosition); //end point following the drag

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
        if (moveToTarget && !isDragging)
        {
            //create the moveTargert position to tell object where it should move
            //vector3 - data for 3d postion for x,y,z, create a new instance with target xz,TRANSFORM Y to keep it from going up and down
            Vector3 moveTarget = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            //transform is current position, Lerp (liner interpolation) moves object from transform to target
            //time.delta creates a consistent smooth speed
            //transform.position = Vector3.Lerp(transform.position, moveTarget, moveSpeed * Time.deltaTime);

            // Weight-independent application of force - slow to move
            rb.AddForce((moveTarget - transform.position).normalized * moveSpeed, ForceMode.VelocityChange);
            
            /*
            Alternate method of movement using Rigidbody.MovePosition 
            - Moves more instantaneously than Rigidbody.AddForce but sometimes does not move forward as intended
            
            UnityEngine.Debug.Log("Current target: " + moveTarget);
            UnityEngine.Debug.Log("Current forward: " + transform.forward);
            moveTarget = Vector3.Scale(moveTarget, transform.forward) * moveSpeed * Time.fixedDeltaTime; 
            UnityEngine.Debug.Log("New target after transform.forward multiplication: " + moveTarget);
            rb.MovePosition(transform.position + moveTarget); // Move from current position to moveTarget position
            */

            // UnityEngine.Debug.Log("Current position:" + transform.position + "\nTarget position: " + targetPosition);
            // UnityEngine.Debug.Log("Current velocity: " + rb.velocity);
            //stop adding force once the object reaches the approximate target position
            if (Vector3.Distance(transform.position, moveTarget) < 100.0f)
            {
                stopShip(rb);
            }

        }
    }
}

