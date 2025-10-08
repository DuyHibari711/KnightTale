using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour, Interactable
{
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;
    private AudioManager audioManager;


    private int dialogueIndex;
    private bool isTyping, isDialogueActive;
    private enum QuestState { NotStarted, InProgress, Completed}
    private QuestState questState = QuestState.NotStarted;

    void Start()
    {
        audioManager = FindObjectOfType<AudioManager>();
        dialogueUI = DialogueController.Instance;
    }
    void Update()
    {
        if (isDialogueActive && Input.GetKeyDown(KeyCode.Return))
        {
            Interact();
        }
    }

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if(dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
            return;

        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        SyncQuestState();

        if (questState == QuestState.NotStarted)
        {
            dialogueIndex = 0;
        }
        else if (questState == QuestState.InProgress)
        {
            dialogueIndex = dialogueData.questInProgressIndex;
        }
        else if (questState == QuestState.Completed)
        {
            // Chỉ gọi hoàn thành ở cuối đoạn hội thoại
            dialogueIndex = dialogueData.questCompletedIndex;
        }

        isDialogueActive = true;

        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcImage);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
    }


    private void SyncQuestState()
    {
        if (dialogueData.quest == null) return;

        string questID = dialogueData.quest.questID;

        if (QuestController.Instance.IsQuestActive(questID))
        {
            var quest = QuestController.Instance.activateQuests.Find(q => q.QuestID == questID);
            if (quest != null && quest.IsCompleted)
            {
                questState = QuestState.Completed;
            }
            else
            {
                questState = QuestState.InProgress;
            }
        }
        else
        {
            questState = QuestState.NotStarted;
        }
    }


    void NextLine() 
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }

        dialogueUI.ClearChoices();

        if(dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex]) 
        {
            EndDialogue();
            return;
        }

        foreach(DialogueChoice dialogueChoice in dialogueData.choices) 
        {
            if(dialogueChoice.dialogueIndex == dialogueIndex) 
            {
                DisplayChoices(dialogueChoice);
                return;
            }
        }

        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            DisplayCurrentLine();
        }
        else 
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine() 
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");

        if (audioManager != null)
            audioManager.PlaySFXNPC();

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex]) 
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed) ;
        }

        isTyping=false;
        
        if(dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex]) 
        {
            yield return new WaitForSeconds(dialogueData.autoProgessDelay);
            NextLine();
        }
    }

    void DisplayChoices(DialogueChoice choice) 
    {
        for (int i = 0; i < choice.choices.Length; i++) 
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            bool giveQuest = choice.givesQuest[i];
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex, giveQuest));
        }
    }

    void ChooseOption(int nextIndex, bool giveQuest) 
    {
        if (giveQuest) 
        {
            QuestController.Instance.AcceptQuest(dialogueData.quest);
            questState = QuestState.InProgress;
        }
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine() 
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);

        // ✅ Thực hiện hoàn thành nhiệm vụ
        if (questState == QuestState.Completed)
        {
            QuestController.Instance.CompleteQuest(dialogueData.quest.questID);

            // 🎁 Spawn phần thưởng ra đất
            if (dialogueData.quest != null)
            {
                foreach (var reward in dialogueData.quest.rewards)
                {
                    // ⬇ lấy ItemDictionary bằng FindObjectOfType
                    ItemDictionary itemDictionary = FindObjectOfType<ItemDictionary>();
                    GameObject itemPrefab = itemDictionary.GetItemPrefab(reward.itemID);
                    if (itemPrefab != null)
                    {
                        Vector3 dropPosition = transform.position + transform.forward + Vector3.up * 0.5f;
                        GameObject droppedItem = Instantiate(itemPrefab, dropPosition, Quaternion.identity);

                        Item item = droppedItem.GetComponent<Item>();
                        if (item != null)
                        {
                            item.quantity = reward.amount;
                            item.UpdateQuantityDisplay();
                        }
                    }
                }
            }
        }
    }



}
