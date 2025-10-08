using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TheEndController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioClip bgm;

    private void Start()
    {
        PlayBGM();
    }
    public void PlayBGM()
    {
        bgmSource.clip = bgm;
        bgmSource.Play();
    }
    public void OnSceneMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void OnExitGame()
    {
        Application.Quit();
    }
}
