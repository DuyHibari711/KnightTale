using System.Collections.Generic;
using UnityEngine;

public class HotbarSkillController : MonoBehaviour
{
    public GameObject hotbarPanel;
    public GameObject slotPrefab;
    public int slotCount = 4;
    private Dictionary<string, float> cooldownTimers = new();

    void Awake()
    {
        if (hotbarPanel.transform.childCount == 0)
            for (int i = 0; i < slotCount; i++)
                Instantiate(slotPrefab, hotbarPanel.transform);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) UseSkill(0);
        if (Input.GetKeyDown(KeyCode.W)) UseSkill(1);
        if (Input.GetKeyDown(KeyCode.E)) UseSkill(2);
        if (Input.GetKeyDown(KeyCode.R)) UseSkill(3);
        UpdateCooldowns();
    }

    /*────────────────────────────────────────────*/
    private void UseSkill(int slot)
    {
        if (slot < 0 || slot >= hotbarPanel.transform.childCount) return;

        SkillSlot s = hotbarPanel.transform.GetChild(slot).GetComponent<SkillSlot>();
        if (s == null || s.currentSkill == null) return;

        var drag = s.currentSkill.GetComponent<SkillDragHandler>();
        if (drag == null) return;

        string id = drag.SkillID;
        if (!SkillController.Instance.IsUnlocked(id)) return;

        // Check cooldown
        if (cooldownTimers.ContainsKey(id))
        {
            Debug.Log($"Skill {id} đang cooldown: {cooldownTimers[id]:F2}s");
            return;
        }

        GameObject prefab = SkillManager.Instance.GetSkillPrefab(id);
        if (prefab == null) { Debug.LogWarning($"No skill prefab for {id}"); return; }

        int dir = PlayerController.instance.FacingDirection;
        PlayerController.instance.UseSkill(id, dir);

        // Lấy cooldown từ prefab
        float cooldown = 0f;
        if (prefab.TryGetComponent(out SkillAOE aoe)) cooldown = aoe.cooldown;
        else if (prefab.TryGetComponent(out SkillBullet bullet)) cooldown = bullet.cooldown;
        else if (prefab.TryGetComponent(out SummonSkill summon)) cooldown = summon.cooldown;
        else if (prefab.TryGetComponent(out SkillBuff buff)) cooldown = buff.cooldown;

        if (cooldown > 0)
        {
            cooldownTimers[id] = cooldown;
            Debug.Log($"Skill {id} đang hồi chiêu trong {cooldown}s");
        }
    }


    /*──────── Lưu / Load icon hot-bar (vẫn dùng iconPrefab) ───────*/
    public List<HotbarSkillSaveData> GetHotbarSkills()
    {
        var data = new List<HotbarSkillSaveData>();
        foreach (Transform tf in hotbarPanel.transform)
        {
            SkillSlot slot = tf.GetComponent<SkillSlot>();
            if (slot && slot.currentSkill)
            {
                var h = slot.currentSkill.GetComponent<SkillDragHandler>();
                if (h)
                    data.Add(new HotbarSkillSaveData { slotIndex = tf.GetSiblingIndex(), skillID = h.SkillID });
            }
        }
        return data;
    }

    public void SetHotbarSkills(List<HotbarSkillSaveData> saved)
    {
        /* clear */
        foreach (Transform tf in hotbarPanel.transform)
        {
            SkillSlot slot = tf.GetComponent<SkillSlot>();
            if (slot && slot.currentSkill) Destroy(slot.currentSkill);
            if (slot) slot.currentSkill = null;
        }

        /* spawn icon */
        foreach (var d in saved)
        {
            if (d.slotIndex < 0 || d.slotIndex >= hotbarPanel.transform.childCount) continue;

            var slot = hotbarPanel.transform.GetChild(d.slotIndex).GetComponent<SkillSlot>();
            GameObject icon = SkillManager.Instance.GetIconPrefab(d.skillID);         // 🆕 LẤY ICON
            if (icon == null) { Debug.LogWarning($"Icon prefab missing for {d.skillID}"); continue; }

            GameObject inst = Instantiate(icon, slot.transform);
            inst.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            slot.currentSkill = inst;
        }
    }

    private void UpdateCooldowns()
    {
        List<string> keys = new List<string>(cooldownTimers.Keys);
        foreach (string id in keys)
        {
            cooldownTimers[id] -= Time.deltaTime;
            if (cooldownTimers[id] <= 0)
                cooldownTimers.Remove(id);
        }
    }


}
