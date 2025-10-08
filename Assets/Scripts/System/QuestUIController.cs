using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class QuestUIController : MonoBehaviour
{
    public Transform questListContent;
    public GameObject questEntryPrefab;
    public GameObject objectiveTextPrefab;

    private void Start()
    {
        UpdateQuestUI();
    }

    public void UpdateQuestUI()
    {
        if (questListContent == null || questEntryPrefab == null || objectiveTextPrefab == null)
        {
            Debug.LogError("[QuestUIController] Missing references!");
            return;
        }

        foreach (Transform child in questListContent)
        {
            Destroy(child.gameObject);
        }

        foreach (var quest in QuestController.Instance.activateQuests)
        {
            GameObject entry = Instantiate(questEntryPrefab, questListContent);
            var nameTextTransform = entry.transform.Find("QuestNameText");
            var objectiveList = entry.transform.Find("ObjectiveList");

            if (nameTextTransform == null || objectiveList == null)
            {
                Debug.LogError("[QuestUIController] Missing QuestNameText or ObjectiveList in prefab.");
                continue;
            }

            TMP_Text questNameText = nameTextTransform.GetComponent<TMP_Text>();
            questNameText.text = quest.quest.name;

            foreach (var objective in quest.objectives)
            {
                GameObject objTextGO = Instantiate(objectiveTextPrefab, objectiveList);
                TMP_Text objText = objTextGO.GetComponent<TMP_Text>();
                objText.text = $"{objective.description} ({objective.currentAmount} / {objective.requiredAmount})";
            }
        }
    }

}