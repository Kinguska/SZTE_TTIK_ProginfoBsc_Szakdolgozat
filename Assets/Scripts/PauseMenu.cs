using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public bool isPaused = false;
    public GameObject pauseMenuUI;
    GameObject tutorialCanvas;
    CompletedLevel completedLevelUI;
    AudioManager audioManager;
    public GameObject settingsMenuUI;
    
    // Start is called before the first frame update
    void Start()
    {
        tutorialCanvas = GameObject.FindWithTag("tutorialInfoCanvas");
        completedLevelUI = GameObject.Find("Canvas (1)").GetComponent<CompletedLevel>();
        Time.timeScale = 1;
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && completedLevelUI.levelCompleteUI.activeSelf == false)
        {
            if (isPaused && settingsMenuUI.activeSelf == false)
            {
                ResumeGame();
            }
            else if (!isPaused && settingsMenuUI.activeSelf == false)
            {
                PauseGame();
            }
            else if (isPaused && settingsMenuUI.activeSelf == true)
            {
                settingsMenuUI.SetActive(false);
                pauseMenuUI.SetActive(true);
            }
        }
    }
    
    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0;
        isPaused = true;
        
        if (tutorialCanvas != null)
        {
            tutorialCanvas.SetActive(false);
        }
    }
    
    public void ResumeGame()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1;
        isPaused = false;
        
        if (tutorialCanvas != null)
        {
            tutorialCanvas.SetActive(true);
        }
    }
}
