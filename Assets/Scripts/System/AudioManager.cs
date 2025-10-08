using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class AudioManager : MonoBehaviour
{
    [Header("Manager")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("BGM and Player")]
    [SerializeField] private AudioClip bgm;
    [SerializeField] private AudioClip sfxAttack;
    [SerializeField] private AudioClip sfxJump;
    [SerializeField] private AudioClip sfxRun;
    [SerializeField] private AudioClip sfxHit;
    [SerializeField] private AudioClip sfxCollect;

    [Header("Enemy")]
    [SerializeField] private AudioClip sfxExplode;

    [Header("NPC")]
    [SerializeField] private AudioClip sfxNPC;

    [Header("System")]
    [SerializeField] private AudioClip sfxSave;

    [Header("UI Settings")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private float runCooldown = 0.3f; 
    private float lastRunTime = -999f; 
    private float delaySave = 0.8f;
    void Start()
    {
        PlayBGM();

        // Load volume từ PlayerPrefs (nếu có), gán vào slider và source
        float savedMusicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float savedSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicSlider.value = savedMusicVolume;
        sfxSlider.value = savedSFXVolume;

        bgmSource.volume = savedMusicVolume;
        sfxSource.volume = savedSFXVolume;

        // Đăng ký sự kiện thay đổi
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }
    public void SetMusicVolume(float volume)
    {
        bgmSource.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxSource.volume = volume;
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void PlayBGM() 
    {
        bgmSource.clip = bgm;
        bgmSource.Play();
    }
    public void PlaySFXAttack() 
    {
        sfxSource.PlayOneShot(sfxAttack);
    }
    public void PlaySFXJump() 
    {
        sfxSource.PlayOneShot(sfxJump);
    }
    public void PlaySFXRun() 
    {
        if (Time.time - lastRunTime >= runCooldown)
        {
            sfxSource.PlayOneShot(sfxRun);
            lastRunTime = Time.time;
        }
    }
    public void PlaySFXHit()
    {
        sfxSource.PlayOneShot(sfxHit);
    }
    public void PlaySFXCollect()
    {
        sfxSource.PlayOneShot(sfxCollect);
    }
    public void PlaySFXExolode()
    {
        sfxSource.PlayOneShot(sfxExplode);
    }

    public void PlaySFXSave()
    {
        Invoke(nameof(PlaySFXSaveNow), delaySave);
    }
    private void PlaySFXSaveNow()
    {
        sfxSource.PlayOneShot(sfxSave);
    }

    public void PlaySFXNPC() 
    {
        sfxSource.PlayOneShot(sfxNPC);
    }

}
