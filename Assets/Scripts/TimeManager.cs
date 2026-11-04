using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimeManager : MonoBehaviour
{
    // For the Text UI, use TMP_Text
    // Make it public in order to add the Timer and Slope Name GameObjects in Unity Inspector
    public TMP_Text timerText;
    public TMP_Text slopeNumber;
    // Used to track time
    private float elapsedTime;
    // Used to stop timer
    private bool timerRunning = true;   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Checks for the current scene's build index value, adds it to a string variable, and applies it to the SlopeName HUD text
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        string slope = "SLOPE " + sceneIndex.ToString();
        slopeNumber.text = slope;
    }

    // Update is called once per frame
    void Update()
    {
        //if timerRunning is true, will track the minutes and seconds each frame and add it as a string variable (formattedTime) in a legible format to the timer Timer text UI GameObject
        if (timerRunning)   // If timerRunning is true, then do the following
        {
            // Set elapsedTime to current delta time and increment/add to it every second
            elapsedTime += Time.deltaTime;

            // Set minutes to an absolute integer
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);

            // Set seconds to an absolute integer
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            // Set formattedTime to a string using the minutes and seconds integers
            string formattedTime = string.Format(" TIME {0:00}:{1:00}", minutes, seconds);
            timerText.text = formattedTime; // Set Timer UI text to the formattedTime string (text)
        }
    }

    public void StopTimer()
    {
        timerRunning = false;
    }
}
