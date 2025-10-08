using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioClip bgm;
    private string savePath;

    private void Start()
    {
        savePath = Path.Combine(Application.persistentDataPath, "saveData.json");
        Debug.Log("Save path: " + savePath);
        PlayBGM();
    }
    public void PlayBGM()
    {
        bgmSource.clip = bgm;
        bgmSource.Play();
    }
    public void OnNewGame()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath); // Xóa file lưu cũ
            Debug.Log("🗑 Đã xóa save cũ, bắt đầu chơi mới.");
        }

        // Load map đầu tiên, ví dụ "Area1"
        SceneManager.LoadScene("ForestMap");
    }

    public void OnContinueGame()
    {
        string path = Path.Combine(Application.persistentDataPath, "saveData.json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);

            if (saveData != null && !string.IsNullOrEmpty(saveData.sceneName))
            {
                Debug.Log("Tiếp tục game: " + saveData.sceneName);
                SceneManager.LoadScene(saveData.sceneName);
            }
            else
            {
                Debug.LogError("Dữ liệu load bị lỗi hoặc thiếu sceneName!");
            }
        }
        else
        {
            Debug.LogWarning("Không tìm thấy file save!");
        }
    }

    public void OnExitGame()
    {
        Debug.Log("👋 Thoát game!");
        Application.Quit();
    }
}