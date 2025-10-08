using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;
    public float minDropDistance = 2f;
    public float maxDropDistance = 3f;
    public static BagController bagController;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        bagController = BagController.Instance;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent; //Save OG parent
        transform.SetParent(transform.root); //Above other canvas'
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.3f; //Semi-transparent during drag
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform.parent as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);
        GetComponent<RectTransform>().localPosition = localPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; // Enables raycasts
        canvasGroup.alpha = 1f; // No longer transparent

        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>(); // Slot where item dropped
        if (dropSlot == null)
        {
            GameObject dropItem = eventData.pointerEnter;
            if (dropItem != null)
            {
                dropSlot = dropItem.GetComponentInParent<Slot>();
            }
        }
        Slot originalSlot = originalParent.GetComponent<Slot>();

        if (dropSlot != null)
        {
            // Slot has an item - swap items
            if (dropSlot.currentItem != null)
            {
                Item draggedItem = GetComponent<Item>();
                Item targetItem = dropSlot.currentItem.GetComponent<Item>();

                if (draggedItem.ID == targetItem.ID) 
                {
                    targetItem.AddToStack(draggedItem.quantity);
                    originalSlot.currentItem = null;
                    Destroy(gameObject);
                }
                else
                {
                    dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                    originalSlot.currentItem = dropSlot.currentItem;
                    dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    transform.SetParent(dropSlot.transform);
                    dropSlot.currentItem = gameObject;
                    GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                }
            }
            else
            {
                originalSlot.currentItem = null;
                transform.SetParent(dropSlot.transform);
                dropSlot.currentItem = gameObject;
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
        }
        else
        {
            if (!IsWithinBag(eventData.position))
            {
                DropItem(originalSlot);
            }
            else 
            {
                transform.SetParent(originalParent);
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
        }
    }

    bool IsWithinBag( Vector2 mousePosition) 
    {
        RectTransform bagRect = originalParent.parent.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(bagRect, mousePosition);
    }

    void DropItem(Slot originalSlot)
    {
        Item item = GetComponent<Item>();
        int quantity = item.quantity;

        if (quantity > 1) 
        {
            item.RemoveFromStack();
            transform.SetParent(originalParent);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            quantity = 1;
        }
        else 
        {
            originalSlot.currentItem = null ;
        }

        originalSlot.currentItem = null;

        Transform playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        if (playerTransform == null) return;

        // Lấy vị trí chuột trên thế giới
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float dir = mouseWorldPos.x >= playerTransform.position.x ? 1f : -1f;

        // Offset theo hướng chuột (trái hoặc phải)
        Vector2 dropOffset = new Vector2(3.0f * dir, - 1.3f);
        Vector2 dropPosition = (Vector2)playerTransform.position + dropOffset;

        GameObject dropItem = Instantiate(gameObject, dropPosition, Quaternion.identity);
        dropItem.transform.localScale = Vector3.one;
        Item droppedItem = dropItem.GetComponent<Item>();
        droppedItem.quantity = 1;

        var bounce = dropItem.GetComponent<BounceEffect>();
        if (bounce != null)
            bounce.StartBounce();

        if (quantity <= 1 && originalSlot.currentItem == null) 
        {
            Destroy(gameObject);
        }
        BagController.Instance.RebuildItemCounts();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Right)
        {
            SplitStack();
        }
    }

    public void SplitStack()
    {
        Item item = GetComponent<Item>();
        if (item == null || item.quantity <= 1)
        {
            Debug.Log("Không thể chia stack vì số lượng <= 1");
            return;
        }

        int splitAmount = item.quantity / 2;
        if (splitAmount <= 0)
        {
            Debug.Log("splitAmount = 0 nên không chia");
            return;
        }

        Debug.Log($"Splitting item. Original quantity: {item.quantity}, Split amount: {splitAmount}");

        item.RemoveFromStack(splitAmount);

        GameObject newItem = item.CloneItem(splitAmount);

        if (bagController == null || newItem == null) return;

        foreach (Transform slotTranform in bagController.bagPanel.transform)
        {
            Slot slot = slotTranform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                slot.currentItem = newItem;
                newItem.transform.SetParent(slot.transform);
                newItem.transform.localScale = Vector3.one;
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                return;
            }
        }

        // Nếu không có slot trống
        item.AddToStack(splitAmount);
        Destroy(newItem);
    }

}
