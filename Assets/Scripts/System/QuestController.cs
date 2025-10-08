using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }

    public List<QuestProgress> activateQuests = new();
    public List<QuestProgress> completedQuests = new();

    private QuestUIController questUI;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindObjectOfType<QuestUIController>();
        BagController.Instance.OnBagChanged += CheckBagForQuests;
    }

    public void AcceptQuest(Quest quest)
    {
        if (IsQuestActive(quest.questID) || IsQuestCompleted(quest.questID)) return;

        activateQuests.Add(new QuestProgress(quest));
        CheckBagForQuests();
        questUI.UpdateQuestUI();
    }

    public bool IsQuestActive(string questID)
    {
        return activateQuests.Exists(q => q.QuestID == questID);
    }

    public bool IsQuestCompleted(string questID)
    {
        return completedQuests.Exists(q => q.QuestID == questID);
    }

    // ✅ Chỉ cập nhật số lượng item, KHÔNG tự đánh dấu hoàn thành
    public void CheckBagForQuests()
    {
        Dictionary<int, int> itemCounts = BagController.Instance.GetItemCount();

        foreach (QuestProgress quest in activateQuests)
        {
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.CollectItem) continue;
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue;

                int newAmount = itemCounts.TryGetValue(itemID, out int count)
                    ? Mathf.Min(count, questObjective.requiredAmount)
                    : 0;

                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
        }

        questUI.UpdateQuestUI();
    }

    public void CompleteQuest(string questID)
    {
        var quest = activateQuests.Find(q => q.QuestID == questID);
        if (quest != null && quest.IsCompleted)
        {
            activateQuests.Remove(quest);
            completedQuests.Add(quest);

            questUI.UpdateQuestUI();
        }
    }

    public void LoadQuestProgress(List<QuestProgress> saveQuests)
    {
        activateQuests = saveQuests;
        completedQuests = new(); 
        CheckBagForQuests();
        questUI.UpdateQuestUI();
    }
}