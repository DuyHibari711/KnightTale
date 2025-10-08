using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public string sceneName;
    public Vector2 playerPosition;
    public float currentHealth;
    public int damage;
    public int defense;
    public int currentExp;
    public int currentLevel;
    public List<BagSaveData> bagSaveData;
    public List<BagSaveData> hotBarSaveData;
    public List<QuestProgress> questProgressData;
    public int skillPoints;
    public List<string> unlockedSkills;
    public List<HotbarSkillSaveData> hotbarSkillSaveData;
}