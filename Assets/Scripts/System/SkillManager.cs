using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public static SkillManager Instance;

    [System.Serializable]
    public class SkillEntry
    {
        public string skillID;          // “Fire”, “Ice”, …
        public GameObject iconPrefab;       // Icon UI (kéo – thả)
        public GameObject skillPrefab;      // Prefab thật (đạn/AOE/Summon…)
    }

    [Header("Đăng ký tất cả kỹ năng")]
    public List<SkillEntry> skillEntries = new();

    private Dictionary<string, GameObject> idToIconPrefab;   // 🆕
    private Dictionary<string, GameObject> idToSkillPrefab;  // 🆕

    /*──────────────────────────*/
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            BuildDict();
        }
        else Destroy(gameObject);
    }

    private void BuildDict()
    {
        idToIconPrefab = new();
        idToSkillPrefab = new();

        foreach (var e in skillEntries)
        {
            if (!string.IsNullOrEmpty(e.skillID))
            {
                if (e.iconPrefab && !idToIconPrefab.ContainsKey(e.skillID))
                    idToIconPrefab.Add(e.skillID, e.iconPrefab);

                if (e.skillPrefab && !idToSkillPrefab.ContainsKey(e.skillID))
                    idToSkillPrefab.Add(e.skillID, e.skillPrefab);
            }
        }
    }

    /*── API ───────────────────*/
    public GameObject GetIconPrefab(string id) => idToIconPrefab.TryGetValue(id, out var pf) ? pf : null;
    public GameObject GetSkillPrefab(string id) => idToSkillPrefab.TryGetValue(id, out var pf) ? pf : null;
}
