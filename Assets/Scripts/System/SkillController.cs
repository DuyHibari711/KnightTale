using System;
using System.Collections.Generic;
using UnityEngine;

public class SkillController : MonoBehaviour
{
    public static SkillController Instance;

    private HashSet<string> unlockedSkills = new HashSet<string>();

    public event Action<string> onSkillUnlocked;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Mở kỹ năng (gọi từ cây kỹ năng hoặc sự kiện)
    public void Unlock(string skillID)
    {
        if (unlockedSkills.Add(skillID))
        {
            Debug.Log($"[SkillController] Unlocked skill: {skillID}");
            onSkillUnlocked?.Invoke(skillID);
        }
        else
        {
            Debug.Log($"[SkillController] Skill already unlocked: {skillID}");
        }
    }


    // Kiểm tra xem kỹ năng có mở chưa
    public bool IsUnlocked(string skillID) => unlockedSkills.Contains(skillID);

    // Trả về danh sách kỹ năng đã mở
    public List<string> GetUnlockedSkills()
    {
        return new List<string>(unlockedSkills);
    }

    // Load lại các kỹ năng đã mở từ danh sách
    public void LoadUnlockedSkills(List<string> skillIDs)
    {
        unlockedSkills = new HashSet<string>(skillIDs);
        foreach (string id in skillIDs)
        {
            onSkillUnlocked?.Invoke(id); // để hệ thống UI hiển thị lại trạng thái mở
        }
    }

}