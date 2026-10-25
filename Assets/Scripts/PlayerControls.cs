using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    //Variables & Classes
    public float speed = 4f;
    public float downhillSpeed = 6f;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent < Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Get value of horizontal input
        float xInput = 0;
        //Get value of vertical input
        float yInput = 0;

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
                yInput -= speed;
            }
        }

        rb.linearVelocity = new Vector2(xInput, yInput-downhillSpeed);
    }
}