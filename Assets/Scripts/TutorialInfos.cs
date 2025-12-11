using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialInfos : MonoBehaviour
{
    private GameObject player;
    bool playerIsClose = false;
    
    GameObject InfoPanel;
    GameObject infoText;
    
    void Awake()
    {
        InfoPanel = GameObject.Find("Info");
        infoText = GameObject.Find("InfoText");
    }
    
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player"); 
        InfoPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerIsClose = true;
            InfoPanel.SetActive(true);
            ShowText(gameObject.name);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerIsClose = false;
            InfoPanel.SetActive(false);
        }
    }

    void ShowText(string name)
    {
        switch (name)
        {
            case "InfoAcid":
                infoText.GetComponent<TextMeshProUGUI>().text = "Under you there is acid. It will kill you, if you fall into it.";
                break;
            case "InfoShooting":
                infoText.GetComponent<TextMeshProUGUI>().text = "You can shoot with the \"left mouse button\".";
                break;
            case "InfoLaser":
                infoText.GetComponent<TextMeshProUGUI>().text = "The active laser will kill you. Turn it off with press down the button with a crate.";
                break;
            case "InfoEnemy":
                infoText.GetComponent<TextMeshProUGUI>().text = "Enemies will try to shoot you. Kill them before that.";
                break;
            case "InfoLadder":
                infoText.GetComponent<TextMeshProUGUI>().text = "You can climb with the \"up arrow\".";
                break;
            case "InfoSpikes":
                infoText.GetComponent<TextMeshProUGUI>().text = "You can crouch with \"ctrl\". Don't touch the spikes!";
                break;
            case "InfoLever":
                infoText.GetComponent<TextMeshProUGUI>().text = "Press \"E\" to move the lever and start the moving platform.";
                break;
            case "InfoBarrel":
                infoText.GetComponent<TextMeshProUGUI>().text = "You can blow up the barrels only with your special bullet! \n Use the \"rigth mouse button\".";
                break;
            case "InfoSpecialBullet":
                infoText.GetComponent<TextMeshProUGUI>().text = "You have to wait some time to use your special bullet again. \n Check the icon in the top-left corner.";
                break;
            case "InfoDoor":
                infoText.GetComponent<TextMeshProUGUI>().text = "Press \"E\" to open the door and complete this level.";
                break;
        }
        
    }

}
