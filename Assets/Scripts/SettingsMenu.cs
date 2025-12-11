using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    public bool isMusicOn = true;
    public GameObject musicOnButton;
    public GameObject musicOffButton;
    MenuManager menuManager;
    AudioManager audioManager;
    public GameObject settingsUI;
    public GameObject pauseUI;

    private float defaultVolume;
    private float tutorialVolume;
    private float level1Volume;
    private float level2Volume;
    private float level3Volume;
    private float level4Volume;
    private float level5Volume;
    
    // Start is called before the first frame update
    void Start()
    {
        menuManager = GameObject.Find("GameManager").GetComponent<MenuManager>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        defaultVolume = PlayerPrefs.GetFloat("DefaultMusicVolume", 1f);
        tutorialVolume = PlayerPrefs.GetFloat("TutorialMusicVolume", 0.4f);
        level1Volume = PlayerPrefs.GetFloat("Level1MusicVolume", 1f);
        level2Volume = PlayerPrefs.GetFloat("Level2MusicVolume", 0.6f);
        level3Volume = PlayerPrefs.GetFloat("Level3MusicVolume", 0.7f);
        level4Volume = PlayerPrefs.GetFloat("Level4MusicVolume", 0.55f);
        level5Volume = PlayerPrefs.GetFloat("Level5MusicVolume", 0.6f);
        isMusicOn = PlayerPrefs.GetInt("IsMusicOn", 1) == 1;
        
        if (isMusicOn)
        {
            switch (menuManager.currentScene.buildIndex)
            {
                case 0: // Main Menu
                    audioManager.music.volume = defaultVolume;
                    break;
                case 1: // Tutorial Scene
                    audioManager.music.volume = tutorialVolume;
                    break;
                case 2: // Level 1
                    audioManager.music.volume = level1Volume;
                    break;
                case 3: // Level 2
                    audioManager.music.volume = level2Volume;
                    break;
                case 4: // Level 3
                    audioManager.music.volume = level3Volume;
                    break;
                case 5: // Level 4
                    audioManager.music.volume = level4Volume;
                    break;
                case 6: // Level 5
                    audioManager.music.volume = level5Volume;
                    break;
            }
        }
        else
        {
            audioManager.music.volume = 0f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OpenSettingsMenu()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        settingsUI.SetActive(true);
        pauseUI.SetActive(false);
        musicOnButton.SetActive(isMusicOn);
        musicOffButton.SetActive(!isMusicOn);
    }
    
    public void CloseSettingsMenu()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        settingsUI.SetActive(false);
        pauseUI.SetActive(true);
        
    }
    
    public void MusicOnOrOff()
    {
        isMusicOn = !isMusicOn;
        if (isMusicOn)
        {
            PlayerPrefs.SetInt("IsMusicOn", 1);
            switch (menuManager.currentScene.buildIndex)
            {
                case 0: // Main Menu
                    audioManager.music.volume = defaultVolume;
                    break;
                case 1: // Tutorial Scene
                    audioManager.music.volume = tutorialVolume;
                    break;
                case 2: // Level 1
                    audioManager.music.volume = level1Volume;
                    break;
                case 3: // Level 2
                    audioManager.music.volume = level2Volume;
                    break;
                case 4: // Level 3
                    audioManager.music.volume = level3Volume;
                    break;
                case 5: // Level 4
                    audioManager.music.volume = level4Volume;
                    break;
                case 6: // Level 5
                    audioManager.music.volume = level5Volume;
                    break;
            }
            audioManager.music.Play();
            musicOnButton.SetActive(true);
            musicOffButton.SetActive(false);
        }
        else
        {
            PlayerPrefs.SetInt("IsMusicOn", 0);
            audioManager.music.volume = 0f;
            audioManager.music.Pause();
            musicOnButton.SetActive(false);
            musicOffButton.SetActive(true);
        }
    }
}
