using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    private void Start()
    {
        gameObject.SetActive(false); // Ẩn FinishPoint khi scene bắt đầu
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FindObjectOfType<SaveController>()?.SaveGame();
            SceneController.instance.NextLevel();
        }
    }

    // Hàm để hiện FinishPoint từ bên ngoài
    public void ShowFinishPoint()
    {
        gameObject.SetActive(true);
    }
}