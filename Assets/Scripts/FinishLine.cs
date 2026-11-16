using UnityEngine;
using UnityEngine.SceneManagement;


public class FinishLine : MonoBehaviour
{
    public TimeManager timerHud;
    public GameObject skier;
    private PlayerControls playerControls;
    public GameObject winPanel;
    public AudioClip cheer; //The actual sound effect that is played
    private AudioSource audioSource; //Game component that acts like a speaker, emitting sound effects from the position of the GameObject

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        winPanel.SetActive(false);
        audioSource = GetComponent<AudioSource>();
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        //Disables the skier's input
        //Calls the StopTimer() function from the TimerManager.cs script
        //Uses the Invoke method to call the LoadNextScene() function after a 5 second delay
        if (collision.gameObject == skier)
        {
            // Stop player movement on collision
            playerControls.inputEnabled = false;

            // Call StopTimer() function from timerScript
            timerHud.StopTimer();

            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(cheer); //PlayOneShot plays an audioclip once
            }

            winPanel.SetActive(true);

            // Invoke a method with a delay
            Invoke("LoadNextScene", 2.5f); // Change 5f to your desired delay
        }
    }

    public void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        //If the nextScene index value exceeds or equals the number of scenes in the build, the start menu is loaded
        //The last index is one less than the count
        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(0);
        }
        //Loads next scene if one exists
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
