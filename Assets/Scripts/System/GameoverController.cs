using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameoverController : MonoBehaviour
{
    [SerializeField] public GameObject gameOverUI;
    private bool isGameOver = false;

    void Start()
    {
        gameOverUI.SetActive(false); 
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        StartCoroutine(ShowGameOver());
    }

    private IEnumerator ShowGameOver()
    {
        gameOverUI.SetActive(true);

        // Nếu muốn giữ lại hiệu ứng fade in
        CanvasGroup canvasGroup = gameOverUI.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            float duration = 1f;
            float t = 0f;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / duration);
                yield return null;
            }

            canvasGroup.alpha = 1f;

            // Chờ để animation chết có thời gian chạy xong
            yield return new WaitForSecondsRealtime(1f);
        }

        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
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

    public void QuitGame()
    {
        Application.Quit();
    }
}
