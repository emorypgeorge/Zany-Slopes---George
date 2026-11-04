using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{

    public Slider volumeSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //If the player does not have a savedVolume, it will set the volume to 1 (full volume)
        if (!PlayerPrefs.HasKey("savedVolume"))
        {
            PlayerPrefs.SetFloat("savedVolume", 1);
            Load();
        }
        else //Otherwise, the volume defaults to the previously user set volume
        {
            Load();
        }
    }

    // Update is called once per frame
    public void ChangeVolume()
    {
        //This sets the volume value of the AudioListener, a Unity API that plays audio sources within the game, to the same value as the volumeSlider, or your slider UI element.
        AudioListener.volume = volumeSlider.value;
        //Calls the Save() method to save this volume as the preferred volume for future use
        Save();
    }

    private void Load()
    {
        //Gets savedVolume value from preferences and updates the game volume to that saved value
        volumeSlider.value = PlayerPrefs.GetFloat("savedVolume");
        AudioListener.volume = volumeSlider.value;
    }

    private void Save()
    {
        //Saves the users preferred volume from the volume slider into a float named savedVolume
        PlayerPrefs.SetFloat("savedVolume", volumeSlider.value);
    }
}
