using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SkillUIController : MonoBehaviour
{
    [Header("Skill Icons (UI)")]
    public Image[] skillIcons;

    [Header("Điểm kỹ năng")]
    public TMP_Text skillPointText;

    [Header("Màu")]
    public Color lockedColor = Color.gray;
    public Color unlockedColor = Color.white;

    /*── local ──*/
    private bool[] unlocked;
    private GraphicRaycaster ray;
    private EventSystem es;
    private PointerEventData ped;

    void Awake()
    {
        ray = GetComponentInParent<Canvas>().GetComponent<GraphicRaycaster>();
        es = EventSystem.current;
        unlocked = new bool[skillIcons.Length];
    }

    IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();
        UpdateSkillUI();
    }


    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ped = new PointerEventData(es) { position = Input.mousePosition };
            var results = new List<RaycastResult>();
            ray.Raycast(ped, results);

            foreach (var r in results)
            {
                for (int i = 0; i < skillIcons.Length; i++)
                {
                    if (r.gameObject == skillIcons[i].gameObject)
                    {
                        UnlockSkill(i);
                        return;
                    }
                }
            }
        }
    }

    /*──────────────────────────────────────────────────*/
    private void UnlockSkill(int idx)
    {
        if (idx < 0 || idx >= unlocked.Length) return;
        if (unlocked[idx]) return;        // đã mở
        if (Exp.instance.skillPoints <= 0) return;        // hết point

        unlocked[idx] = true;
        Exp.instance.skillPoints--;

        // LẤY SkillID đúng từ component SkillDragHandler 🆕
        string id = skillIcons[idx].GetComponent<SkillDragHandler>().SkillID;
        SkillController.Instance.Unlock(id);

        UpdateSkillUI();
    }

    public void UpdateSkillUI()
    {
        if (skillPointText) skillPointText.text = Exp.instance.skillPoints.ToString();

        for (int i = 0; i < skillIcons.Length; i++)
        {
            string id = skillIcons[i].GetComponent<SkillDragHandler>().SkillID;
            bool isUn = SkillController.Instance.IsUnlocked(id);
            unlocked[i] = isUn;
            skillIcons[i].color = isUn ? unlockedColor : lockedColor;
        }
    }
}
