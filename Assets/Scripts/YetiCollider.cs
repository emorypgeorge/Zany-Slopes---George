using UnityEngine;
using UnityEngine.SceneManagement;

public class YetiCollider : MonoBehaviour
{
    //Variables and Classes
    public Animator animator; //References the Animator component attached to the yeti
    public float speed = 8f; //Yeti speed
    public GameObject skier; //References the skier object in our game world
    public Transform skierCamera; //References the game camera attached to the skier in our game world
    private PlayerControls playercontrols; //References our PlayerControls script that is attached to the skier
    public AudioClip roar; //The actual sound effect that is played
    private AudioSource audioSource; //Game component that acts like a speaker, emitting sound effects from the position of the GameObject (Yeti)
    public float aggressiveDistance = 6f; //Range the yeti will attack the skier within
    private Vector2 direction; //Direction the yeti moves in
    //Behaviors
    public bool followPlayer = false;
    public bool moveRight = false;
    public bool moveDownRight = false;
    public bool moveUpRight = false;
    public bool moveLeft = false;
    public bool moveDownLeft = false;
    public bool moveUpLeft = false;
    public GameObject gameOverPanel;
    public float stopHeight;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playercontrols = skier.GetComponent<PlayerControls>(); //Creates a reference to our skier's PlayerControls script
        audioSource = GetComponent<AudioSource>(); //Creates a reference to our yeti's AudioSource component
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //If the skier is within aggressiveDistance of Yeti
        if (skier.transform.position.y < this.transform.position.y+aggressiveDistance)
        {
            //Behavior sets the direction the yeti will move in
            if (followPlayer)
            {
                //Creates a vector pointing toward the skier from the yeti
                direction = skier.transform.position - this.transform.position;
            }
            else if (moveRight)
            {
                direction = new Vector2(1, 0);
            }
            else if (moveDownRight)
            {
                direction = new Vector2(1, -1);
            }
            else if (moveUpRight)
            {
                direction = new Vector2(1, 1);
            }
            else if (moveLeft)
            {
                direction = new Vector2(-1, 0);
            }
            else if (moveDownLeft)
            {
                direction = new Vector2(-1, -1);
            }
            else if (moveUpLeft)
            {
                direction = new Vector2(-1, 1);
            }
            else
            {
                direction = new Vector2(0, 0);
            }

            direction.Normalize(); //Takes a vector of any length and essentially reduces its length down to 1 while maintaining direction
            transform.Translate(direction * speed * Time.deltaTime); //Moves the yeti in "direction" at "speed"
            animator.SetFloat("speed", speed); //Updates the speed parameter within the yeti Animator to trigger the animation

            if (skier.transform.position.y < stopHeight)
            {
                speed = 0;
            }
        }

    }

    //Unity API Function that takes our collider and checks to see if it collides with another collider in the game world
    //Triggers when two colliders first begin touching each other. One object must have a Rigidbody2D.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Ensures that the object collided with was the skier object and not some other collider from the collision tilemap
        if (collision.gameObject == skier)
        {
            //Detaches the camera from the skier when it collides with the yeti
            //This prevents the screen from rotating with the skier as it is rotated above the yeti's head
            skierCamera.parent = null;

            //Prevents the user from being able to move the skier after it has been captured by the yeti
            playercontrols.inputEnabled = false;

            //Rotates the skier 90 degrees around the z-axis when it comes in contact with the yeti
            //Using Quaternion.Euler(x,y,z) allows us to control rotations around each axis
            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            //We want to move the skier to be above the yeti's head
            //Using this.transform.position.x/y gives us the position relative to the yeti
            //Adding 1 to the y value will move the skier to be just above the yeti's head
            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y+1);

            //Checks to see if the audiosource is already playing
            //If not, the yeti roar will play once
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(roar); //PlayOneShot plays an audioclip once
            }
            speed = 0; //Stops the yeti's movement

            gameOverPanel.SetActive(true);
            //Calls the RestartScene() function with a 5 second timer
            Invoke("RestartScene", 2.5f);
        }        
    }

    void RestartScene()
    {
        //Reloads the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}