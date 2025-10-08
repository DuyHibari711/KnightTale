using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private bool isPlayerInRange = false;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    //Nhấn E để lưu game
    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Checkpoint reached. Saving game...");
            FindObjectOfType<SaveController>().SaveGame();

            if (animator != null)
            {
                animator.SetTrigger("Save");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}
