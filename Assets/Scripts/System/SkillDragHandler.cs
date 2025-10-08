using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class SkillDragHandler : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Refs")]
    [SerializeField] private Canvas dragCanvas;
    [SerializeField] private string skillID;
    [SerializeField] private bool isTemplate = false; // 🆕 Dùng để phân biệt icon gốc trong skill panel

    public string SkillID => skillID;

    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector3 startPos;
    private bool dragging;
    private bool isUnlocked;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (SkillController.Instance != null)
        {
            isUnlocked = SkillController.Instance.IsUnlocked(skillID);
            if (isUnlocked)
                canvasGroup.alpha = 1f;

            SkillController.Instance.onSkillUnlocked += OnSkillUnlocked;
        }
    }

    void OnSkillUnlocked(string unlockedID)
    {
        if (unlockedID == skillID)
        {
            isUnlocked = true;
            canvasGroup.alpha = 1f;
        }
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Right || !isUnlocked) return;

        dragging = true;
        startPos = transform.position;
        originalParent = transform.parent;

        canvasGroup.blocksRaycasts = false;
        transform.SetParent(dragCanvas.transform, true);
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragCanvas.transform as RectTransform,
            e.position, e.pressEventCamera,
            out Vector2 local);
        GetComponent<RectTransform>().anchoredPosition = local;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging) return;
        dragging = false;
        canvasGroup.blocksRaycasts = true;

        SkillSlot slot = e.pointerEnter ? e.pointerEnter.GetComponentInParent<SkillSlot>() : null;

        if (slot == null)
        {
            ResetIcon();
            return;
        }

        // Nếu slot đã có kỹ năng cũ, xóa nó
        if (slot.currentSkill != null)
        {
            Destroy(slot.currentSkill);
        }

        // 🆕 Nếu là template gốc, tạo bản sao để đưa vào hotbar
        if (isTemplate)
        {
            GameObject clone = Instantiate(gameObject, slot.transform);
            clone.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            // Đảm bảo clone không phải là template nữa
            SkillDragHandler cloneHandler = clone.GetComponent<SkillDragHandler>();
            cloneHandler.isTemplate = false;

            slot.currentSkill = clone;

            ResetIcon(); // Trả lại icon gốc về chỗ cũ
        }
        else
        {
            // Nếu là bản clone, cho phép di chuyển vào slot
            transform.SetParent(slot.transform);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            slot.currentSkill = gameObject;
        }
    }

    void ResetIcon()
    {
        transform.SetParent(originalParent);
        transform.position = startPos;
    }
}
