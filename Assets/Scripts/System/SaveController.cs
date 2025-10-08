using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private BagController bagController;
    private HotbarController hotbarController;
    private AudioManager audioManager;
    private QuestController questController;
    private HotbarSkillController hotbarSkillController;

    void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        bagController = FindObjectOfType<BagController>();
        hotbarController = FindObjectOfType<HotbarController>();
        audioManager = FindAnyObjectByType<AudioManager>();
        questController = FindObjectOfType<QuestController>();
        hotbarSkillController = FindObjectOfType<HotbarSkillController>();
        Debug.Log("Save path: " + saveLocation);
        StartCoroutine(DelayedLoadGame());
        LoadGame();
    }
    IEnumerator DelayedLoadGame()
    {
        yield return new WaitForSeconds(0.1f); // đợi mọi thứ init xong
        LoadGame();
    }
    public void SaveGame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerController controller = player.GetComponent<PlayerController>();
        Health health = player.GetComponent<Health>();
        Exp exp = Exp.instance;

        SaveData saveData = new SaveData()
        {
            sceneName = SceneManager.GetActiveScene().name,
            playerPosition = player.transform.position,
            currentHealth = health.currentHealth,
            defense = health.def,                       // 🆕 thủ
            damage = controller.damage,
            currentExp = exp.currentExp,                // 🆕 exp
            currentLevel = exp.currentLevel,           // 🆕 level
            bagSaveData = bagController.GetBagItems(),
            hotBarSaveData = hotbarController.GetHotbarItems(),
            questProgressData = QuestController.Instance.activateQuests,
            skillPoints = exp.skillPoints,
            unlockedSkills = new List<string>(SkillController.Instance.GetUnlockedSkills()),
            hotbarSkillSaveData = hotbarSkillController.GetHotbarSkills(),
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData, true));
        audioManager.PlaySFXSave();
        Debug.Log($"✅ Game saved! HP: {health.currentHealth} | DEF: {health.def} | EXP: {exp.currentExp} | LV: {exp.currentLevel}");
    }



    public void LoadGame()
    {
        if (!File.Exists(saveLocation))
        {
            SaveGame();
            Debug.Log("🔁 No save file found. Created new save.");
            return;
        }

        // Đọc file
        SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
        GameObject player = GameObject.FindGameObjectWithTag("Player");


        bool sceneIsDifferent = saveData.sceneName != SceneManager.GetActiveScene().name;
        Vector3 spawnPos = sceneIsDifferent ? Vector3.zero : (Vector3)saveData.playerPosition;
        player.transform.position = spawnPos;


        Health health = player.GetComponent<Health>();
        health.SetHealth(saveData.currentHealth);
        health.SetDefense(saveData.defense);

        PlayerController controller = player.GetComponent<PlayerController>();
        controller.damage = saveData.damage;

        Exp exp = Exp.instance;
        exp.currentExp = saveData.currentExp;
        exp.currentLevel = saveData.currentLevel;
        exp.expToNextLevel = exp.CalculateExpForLevel(exp.currentLevel);
        exp.skillPoints = saveData.skillPoints;

        bagController.SetBagItems(saveData.bagSaveData);
        hotbarController.SetHotbarItems(saveData.hotBarSaveData);
        QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
        SkillController.Instance.LoadUnlockedSkills(saveData.unlockedSkills);
        hotbarSkillController.SetHotbarSkills(saveData.hotbarSkillSaveData);

        Debug.Log($"✅ Game loaded! HP: {saveData.currentHealth} | DEF: {saveData.defense} | DMG: {saveData.damage} | EXP: {saveData.currentExp} | LV: {saveData.currentLevel}");
    }


};
