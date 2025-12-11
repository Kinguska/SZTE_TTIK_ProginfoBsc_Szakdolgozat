using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public Scene currentScene;
    AudioManager audioManager;
    int levelsUnlocked;
    
    // Start is called before the first frame update
    void Start()
    {   
        currentScene = SceneManager.GetActiveScene();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        
        //PlayerPrefs.SetInt("levelsUnlocked", 1);
        levelsUnlocked = PlayerPrefs.GetInt("levelsUnlocked", 1);
        
        if (currentScene.buildIndex == 0)
        {
            LevelsUnlockedButtons(levelsUnlocked);
        }
    }

    // Update is called once per frame
    void Update()
    {
        /*if (SceneManager.GetActiveScene() != SceneManager.GetSceneByBuildIndex(7))
        {
            currentScene = SceneManager.GetActiveScene();
        }*/
    }
    
    public void LevelsUnlockedButtons(int level)
    {
        switch (levelsUnlocked)
        {
            case 1:
                GameObject.Find("Button_lvl2").GetComponent<UnityEngine.UI.Button>().interactable = false;
                GameObject.Find("Button_lvl3").GetComponent<UnityEngine.UI.Button>().interactable = false;
                GameObject.Find("Button_lvl4").GetComponent<UnityEngine.UI.Button>().interactable = false;
                GameObject.Find("Button_lvl5").GetComponent<UnityEngine.UI.Button>().interactable = false;
                break;
            case 2:
                GameObject.Find("Button_lvl2").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl3").GetComponent<UnityEngine.UI.Button>().interactable = false;
                GameObject.Find("Button_lvl4").GetComponent<UnityEngine.UI.Button>().interactable = false;
                GameObject.Find("Button_lvl5").GetComponent<UnityEngine.UI.Button>().interactable = false;
                break;
            case 3:
                GameObject.Find("Button_lvl2").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl3").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl4").GetComponent<UnityEngine.UI.Button>().interactable = false;
                GameObject.Find("Button_lvl5").GetComponent<UnityEngine.UI.Button>().interactable = false;
                break;
            case 4:
                GameObject.Find("Button_lvl2").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl3").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl4").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl5").GetComponent<UnityEngine.UI.Button>().interactable = false;
                break;
            case 5:
                GameObject.Find("Button_lvl2").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl3").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl4").GetComponent<UnityEngine.UI.Button>().interactable = true;
                GameObject.Find("Button_lvl5").GetComponent<UnityEngine.UI.Button>().interactable = true;
                break;
        }
    }
    
    public void StartGameTutorial()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    
    public void StartGame()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }
    
    public void StartLevel2()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }
    
    public void StartLevel3()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(4);
    }
    
    public void StartLevel4()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(5);
    }
    
    public void StartLevel5()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(6);
    }
    
    public void BackToMainMenu()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
    
    public void QuitGame()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Application.Quit();
    }

    public void GameCompleted()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(7);
    }
    
    public void NextLevel()
    {
        audioManager.PlaySFX(audioManager.buttonClickSFX, 0.8f);
        Time.timeScale = 1;
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex >= levelsUnlocked)
        {
            levelsUnlocked = currentSceneIndex;
            PlayerPrefs.SetInt("levelsUnlocked", levelsUnlocked);
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneIndex + 1);
    }
    
    public void RestartLevel()
    {
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneIndex);
    }
}
