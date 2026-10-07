using UnityEngine;
using UnityEngine.InputSystem;

public class YetiControls : MonoBehaviour
{
    //Variables & Classes
    public float speed = 7f;
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Get value of horizontal input
        float xInput = 0;
    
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
        }

        //Move sprite using horizontal input times deltaTime
        Vector2 position = new Vector2(xInput, 0);
        transform.Translate(position * Time.deltaTime);

        //Transition animoator animations based on speed condition and xInput abs value
        animator.SetFloat("speed", Mathf.Abs(xInput));
    }
}
