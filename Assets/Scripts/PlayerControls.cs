using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    //Variables & Classes
    public float speed = 4f; //Only used for horizontal and upward speed
    public float downhillSpeed = 6f; //Default downhill speed - can be affected by pushing and offsetting upward speed
    private Rigidbody2D rb;
    public float pushOffVelocity = 6f;
    public float pushFriction = 4f;
    private float currentPushSpeed = 0f;
    public bool inputEnabled = true;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent < Rigidbody2D>(); //Connects the rigid body componet attached to our skier to our script variable
        animator = GetComponent <Animator>(); //Connects the animator component attached to our skier to our script variable
    }

    // Update is called once per frame
    void Update()
    {
        //Setting up for later
        if (!inputEnabled)
        {
            rb.linearVelocity = new Vector2(0, 0);
            return;
        }

        //Get value of horizontal input
        float xInput = 0;
        //Get value of vertical input
        float yInput = 0;
        bool isPushing = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                xInput -= speed;
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                xInput += speed;
            }
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                yInput += speed;
            }

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                currentPushSpeed = pushOffVelocity;
                isPushing = true;
            }
        }

        //We don't want the push speed to result in a permanent speed increase
        //Subtracting the pushFriction from currentPushSpeed will eventually reduce its value back 0
        //We multiply by deltaTime so that we get the same result across different FPS
        if (currentPushSpeed > 0)
        {
            currentPushSpeed -= pushFriction * Time.deltaTime;
        }

        //Updates the animator boolean based on the value of our script isPushing variable
        animator.SetBool("pushing", isPushing);

        //yInput subtracts the downhillSpeed (normal movement speed) and the currentPushSpeed so that the skier speeds up downhill when pushing
        rb.linearVelocity = new Vector2(xInput, yInput-downhillSpeed-currentPushSpeed);
    }
}