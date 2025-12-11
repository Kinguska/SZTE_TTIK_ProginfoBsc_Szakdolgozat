using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public AudioSource music;
    public AudioSource sfx;
    public AudioSource runSourceSFX;
    public AudioSource climbSourceSFX;
    public AudioSource noBigAmmoSourceSFX;
    public AudioSource sawSourceSFX;
    public AudioSource movingPlatformSourceSFX;
    
    public AudioClip menuMusic;
    public AudioClip tutorialMusic;
    public AudioClip level1Music;
    public AudioClip level2Music;
    public AudioClip level3Music;
    public AudioClip level4Music;
    public AudioClip level5Music;
    
    [Header("Sound Effects")]
    [Header("Player Moving SFX")]
    public AudioClip runSFX;
    public AudioClip jumpSFX;
    public AudioClip landSFX;
    public AudioClip crouchSFX;
    public AudioClip ladderClimbSFX;
    public AudioClip shootSFX;
    public AudioClip shootBigSFX;
    public AudioClip shootNoBigAmmoSFX;
    [Header("Enemy & Respawn SFX")]
    public AudioClip enemyWalkSFX;
    public AudioClip enemyShootSFX;
    public AudioClip enemyHitSFX;
    public AudioClip playerHitSFX;
    public AudioClip deathSFX;
    public AudioClip enemyDeathSFX;
    [Header("Collectibles & UI SFX")]
    public AudioClip coinCollectSFX;
    public AudioClip levelCompleteSFX;
    [Header("Environment SFX")]
    public AudioClip sawMoveSFX;
    public AudioClip barrelExplodeSFX;
    public AudioClip spikeMoveSFX;
    public AudioClip leverPullSFX;
    public AudioClip platformMoveSFX;
    public AudioClip laserSFX;
    public AudioClip buttonToLaserSFX;
    public AudioClip doorOpenerSFX;
    public AudioClip doorOpenSFX;
    public AudioClip victorySFX;
    
    [Header("Menu SFX")]
    public AudioClip buttonClickSFX;
    public AudioClip buttonHoverSFX;
    public AudioClip toggleOnSFX;
    public AudioClip toggleOffSFX;
    public AudioClip sliderChangeSFX;
    
    public float musicVolume = 1f;
    private GameObject[] saws;
    GameObject[] movingPlatforms;
    GameObject[] enemies;
    
    // Start is called before the first frame update
    void Start()
    {
        switch (SceneManager.GetActiveScene())
        {
            case { buildIndex: 0 }:
                music.clip = menuMusic;
                music.volume = musicVolume;
                music.Play();
                break;
            case { buildIndex: 1 }:
                music.clip = tutorialMusic;
                music.volume = musicVolume - 0.6f;
                music.Play();
                break;
            case { buildIndex: 2 }:
                music.clip = level1Music;
                music.volume = musicVolume;
                music.Play();
                break;
            case { buildIndex: 3 }:
                music.clip = level2Music;
                music.volume = musicVolume - 0.4f;
                music.Play();
                break;
            case { buildIndex: 4 }:
                music.clip = level3Music;
                music.volume = musicVolume - 0.3f;
                music.Play();
                break;
            case { buildIndex: 5 }:
                music.clip = level4Music;
                music.volume = musicVolume - 0.45f;
                music.Play();
                break;
            case { buildIndex: 6 }:
                music.clip = level5Music;
                music.volume = musicVolume - 0.4f;
                music.Play();
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0 || SceneManager.GetActiveScene().buildIndex == 2)
        {
            return;
        }
        if (saws == null || saws.Length == 0)
        {
            saws = GameObject.FindGameObjectsWithTag("saw");
            if (saws.Length > 0)
            {
                foreach (var saw in saws)
                {
                    saw.AddComponent<AudioSource>();
                }
            }
        }
        
        if (movingPlatforms == null || movingPlatforms.Length == 0)
        {
            movingPlatforms = GameObject.FindGameObjectsWithTag("movingPlatform");
            if (movingPlatforms.Length > 0)
            {
                foreach (var platform in movingPlatforms)
                {
                    platform.AddComponent<AudioSource>();
                }
            }
        }
        
        if (enemies == null || enemies.Length == 0)
        {
            enemies = GameObject.FindGameObjectsWithTag("enemy");
            if (enemies.Length > 0)
            {
                foreach (var enemy in enemies)
                {
                    enemy.AddComponent<AudioSource>();
                }
            }
        }
        
    }
    
    public void PlaySFX(AudioClip clip, float volume = 1.0f)
    {
        sfx.PlayOneShot(clip, volume);
    }
    
}
