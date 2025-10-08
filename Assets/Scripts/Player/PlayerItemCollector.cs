using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private BagController bagController;
    private AudioManager audioManager;
    
    void Start()
    {
        bagController = FindObjectOfType<BagController>();
        audioManager = FindObjectOfType<AudioManager>();
    }

    // Trong PlayerItemCollector
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            var canvasGroup = collision.GetComponent<CanvasGroup>();
            if (canvasGroup != null && !canvasGroup.blocksRaycasts)
            {
                // Đang được kéo, bỏ qua
                return;
            }

            Item item = collision.GetComponent<Item>();
            if (item != null)
            {
                bool itemAdded = bagController.AddItem(collision.gameObject);

                if (itemAdded)
                {
                    audioManager.PlaySFXCollect();
                    Destroy(collision.gameObject);
                }
            }
        }
    }

}
