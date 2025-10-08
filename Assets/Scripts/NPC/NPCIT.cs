using UnityEngine;

public class NPCInteractionTrigger : MonoBehaviour
{
    private bool playerInRange = false;
    private NPC npc;

    [SerializeField] private GameObject interactUI; 

    private void Start()
    {
        npc = GetComponent<NPC>();
        if (interactUI != null)
            interactUI.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (npc != null && npc.CanInteract())
                npc.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            if (interactUI != null)
                interactUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactUI != null)
                interactUI.SetActive(false);
        }
    }
}
