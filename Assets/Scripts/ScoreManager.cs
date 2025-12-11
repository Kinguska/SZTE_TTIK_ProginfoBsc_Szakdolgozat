using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    private int score = 0;
    private int highScore = 0;
    float currentPlayTime = 0f;
    float currentBestTime = 0f;
    float playTimeLvl1 = 0;
    float playTimeLvl2 = 0;
    float playTimeLvl3 = 0;
    float playTimeLvl4 = 0;
    float playTimeLvl5 = 0;
    float bestTimeLvl1 = 0;
    float bestTimeLvl2 = 0;
    float bestTimeLvl3 = 0;
    float bestTimeLvl4 = 0;
    float bestTimeLvl5 = 0;
    public TextMeshProUGUI timeText;
    public int coinValue = 100;
    public Image blastIcon;
    public TextMeshProUGUI scoreText;
    ShootingWithCursor shootingWithCursor;
    float specialBulletDuration = 20f;
    
    // Start is called before the first frame update
    void Start()
    {
        /*PlayerPrefs.SetFloat("playTimeLvl1", 0);
        PlayerPrefs.SetFloat("playTimeLvl2", 0);
        PlayerPrefs.SetFloat("playTimeLvl3", 0);
        PlayerPrefs.SetFloat("playTimeLvl4", 0);
        PlayerPrefs.SetFloat("playTimeLvl5", 0);
        PlayerPrefs.SetFloat("bestTimeLvl1", 0);
        PlayerPrefs.SetFloat("bestTimeLvl2", 0);
        PlayerPrefs.SetFloat("bestTimeLvl3", 0);
        PlayerPrefs.SetFloat("bestTimeLvl4", 0);
        PlayerPrefs.SetFloat("bestTimeLvl5", 0);*/
        highScore = PlayerPrefs.GetInt("highScore", 0);
        currentPlayTime = 0f;
        bestTimeLvl1 = PlayerPrefs.GetFloat("bestTimeLvl1", 0f);
        bestTimeLvl2 = PlayerPrefs.GetFloat("bestTimeLvl2", 0f);
        bestTimeLvl3 = PlayerPrefs.GetFloat("bestTimeLvl3", 0f);
        bestTimeLvl4 = PlayerPrefs.GetFloat("bestTimeLvl4", 0f);
        bestTimeLvl5 = PlayerPrefs.GetFloat("bestTimeLvl5", 0f);

        switch (SceneManager.GetActiveScene().buildIndex)
        {
            case 2:
                currentBestTime = bestTimeLvl1;
                break;
            case 3:
                currentBestTime = bestTimeLvl2;
                break;
            case 4:
                currentBestTime = bestTimeLvl3;
                break;
            case 5:
                currentBestTime = bestTimeLvl4;
                break;
            case 6:
                currentBestTime = bestTimeLvl5;
                break;
        }
        
        
        
        score = 0;
        shootingWithCursor = GameObject.Find("RotatePoint").GetComponent<ShootingWithCursor>();
        scoreText.text = $"Score: {score.ToString()} \nHigh Score: {highScore.ToString()} \nTime: {currentPlayTime.ToString()} " + "\n\nSpecial Bullet: ";
        if (shootingWithCursor.canBigFire)
        {
            blastIcon.color = new Color(1f, 1f, 1f, 1f);
        }
        else
        {
            blastIcon.color = new Color(1f, 1f, 1f, 0.2f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale != 0 && SceneManager.GetActiveScene().buildIndex != 0 && SceneManager.GetActiveScene().buildIndex != 7)
        {
            currentPlayTime = Time.timeSinceLevelLoad;
        }
        if (SceneManager.GetActiveScene().buildIndex == 0 || SceneManager.GetActiveScene().buildIndex == 7)
        {
            switch (SceneManager.GetActiveScene().buildIndex)
            {
                /*case 2:
                    PlayerPrefs.SetFloat("playTimeLvl1", 0);
                    break;
                case 3:
                    PlayerPrefs.SetFloat("playTimeLvl2", 0);
                    break;
                case 4:
                    PlayerPrefs.SetFloat("playTimeLvl3", 0);
                    break;
                case 5:
                    PlayerPrefs.SetFloat("playTimeLvl4", 0);
                    break;
                case 6:
                    PlayerPrefs.SetFloat("playTimeLvl5", 0);
                    break;*/
                case 7:
                    //PlayerPrefs.SetFloat("playTimeLvl5", currentPlayTime);
                    //PlayerPrefs.SetFloat("bestTimeLvl5", currentBestTime);
                    break;
                    
            }
            currentPlayTime = 0;
            currentBestTime = 0;
        }

        
        switch (SceneManager.GetActiveScene().buildIndex)
        {
            case 2:
                PlayerPrefs.SetFloat("playTimeLvl1", currentPlayTime);
                if (bestTimeLvl1 == 0f || currentPlayTime < bestTimeLvl1)
                {
                    PlayerPrefs.SetFloat("bestTimeLvl1", currentPlayTime);
                    currentBestTime = currentPlayTime;
                }
                break;
            case 3:
                PlayerPrefs.SetFloat("playTimeLvl2", currentPlayTime);
                if (bestTimeLvl2 == 0f || currentPlayTime < bestTimeLvl2)
                {
                    PlayerPrefs.SetFloat("bestTimeLvl2", currentPlayTime);
                    currentBestTime = currentPlayTime;
                }
                break;
            case 4:
                PlayerPrefs.SetFloat("playTimeLvl3", currentPlayTime);
                if (bestTimeLvl3 == 0f || currentPlayTime < bestTimeLvl3)
                {
                    PlayerPrefs.SetFloat("bestTimeLvl3", currentPlayTime);
                    currentBestTime = currentPlayTime;
                }
                break;
            case 5:
                PlayerPrefs.SetFloat("playTimeLvl4", currentPlayTime);
                if (bestTimeLvl4 == 0f || currentPlayTime < bestTimeLvl4)
                {
                    PlayerPrefs.SetFloat("bestTimeLvl4", currentPlayTime);
                    currentBestTime = currentPlayTime;
                }
                break;
            case 6:
                PlayerPrefs.SetFloat("playTimeLvl5", currentPlayTime);
                if (bestTimeLvl5 == 0f || currentPlayTime < bestTimeLvl5)
                {
                    PlayerPrefs.SetFloat("bestTimeLvl5", currentPlayTime);
                    currentBestTime = currentPlayTime;
                }
                break;
            case 7:
                timeText.text = $"Time: {PlayerPrefs.GetFloat("playTimeLvl5").ToString()}s \nBest Time: {PlayerPrefs.GetFloat("bestTimeLvl5").ToString()}s";
                break;
        }

        if (timeText != null)
        {
            timeText.text = $"Time: {currentPlayTime.ToString()}s \nBest Time: {currentBestTime.ToString()}s";
        }
        
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("highScore", highScore);
        }
        if (!shootingWithCursor.canBigFire)
        {
            specialBulletDuration -= Time.deltaTime;
            if (specialBulletDuration <= 0f)
            {
                specialBulletDuration = 20f;
            }
        }
        
        else if (shootingWithCursor.canBigFire)
        {
            specialBulletDuration = 20f;
        }

        scoreText.text = $"Score: {score.ToString()} \nHigh Score: {highScore.ToString()} \nTime: {currentPlayTime.ToString()} " + "\n\nSpecial Bullet: ";
        if (shootingWithCursor.canBigFire)
        {
            blastIcon.color = new Color(1f, 1f, 1f, 1f); 
        }
        else
        {
            blastIcon.color = new Color(1f, 1f, 1f, 0.2f); 
        }
    }
    
    public void AddScore(int value)
    {
        score += value;
        
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("highScore", highScore);
        }
        
        scoreText.text = $"Score: {score.ToString()} \nHigh Score: {highScore.ToString()} \nTime: {currentPlayTime.ToString()} " + "\n\nSpecial Bullet: ";
        if (shootingWithCursor.canBigFire)
        {
            blastIcon.color = new Color(1f, 1f, 1f, 1f); 
        }
        else
        {
            blastIcon.color = new Color(1f, 1f, 1f, 0.2f); 
        }
    }
    
    public void WriteTimeOut()
    {
        
    }
}
