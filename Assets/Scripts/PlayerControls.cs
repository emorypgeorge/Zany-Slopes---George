using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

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
    public bool hasStarted = false;
    public AudioSource sfx;
    public AudioClip bonk;
    public AudioClip whoosh;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent < Rigidbody2D>(); //Connects the rigid body componet attached to our skier to our script variable
        animator = GetComponent <Animator>(); //Connects the animator component attached to our skier to our script variable
        sfx = GetComponent<AudioSource>();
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


        //If the player has not started moving
        if (!hasStarted)
        {
            //If the player presses the down arrow or S key, the bool changes to true
            //This prevents this loop of code from running during the next frame
            //This results in the player movement beginning
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                hasStarted = true;
            }
            //If the player does not push the down arrow or S key, the player remains still
            //The "return" keyword here short-circuits all of the remaining code in the
            //Update() function, resulting in no player movement
            else
            {
                return;
            }
        }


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

        //If no sfx is playing and the player is pushing, play whoosh sound
        if (!sfx.isPlaying && isPushing)
        {
            sfx.PlayOneShot(whoosh);
        }

        //Updates the animator boolean based on the value of our script isPushing variable
        animator.SetBool("pushing", isPushing);

        //yInput subtracts the downhillSpeed (normal movement speed) and the currentPushSpeed so that the skier speeds up downhill when pushing
        rb.linearVelocity = new Vector2(xInput, yInput-downhillSpeed-currentPushSpeed);
    }

    //Plays bonk sound when skiier collides with an object
    private void OnCollisionEnter2D(Collision2D collision)
    {
        sfx.PlayOneShot(bonk);
    }
}