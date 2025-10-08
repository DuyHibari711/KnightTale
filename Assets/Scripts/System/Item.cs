using UnityEngine;
using TMPro;

public enum ItemEffectType
{
    None,
    Heal
}

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;
    public int quantity = 1;
    private TMP_Text quantityText;

    public ItemEffectType effectType = ItemEffectType.None;
    public int effectValue = 0;

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        UpdateQuantityDisplay();
    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount;
        UpdateQuantityDisplay();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity);
        quantity -= removed;
        UpdateQuantityDisplay();
        if (quantity <= 0)
        {
            Destroy(gameObject);
        }
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();

        RectTransform rect = clone.GetComponent<RectTransform>();
        if (rect != null)
        {
            Vector3 localPos = rect.localPosition;
            rect.localPosition = new Vector3(localPos.x, localPos.y, 0f);
        }

        return clone;
    }

    public void UpdateQuantityDisplay()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
        }
    }

    public virtual void UseItem()
    {
        if (quantity <= 0)
        {
            Debug.Log("Item đã hết");
            return;
        }

        switch (effectType)
        {
            case ItemEffectType.Heal:
                Health playerHealth = GameObject.FindWithTag("Player")?.GetComponent<Health>();
                Animator playerAnim = GameObject.FindWithTag("Player")?.GetComponent<Animator>();
                if (playerHealth != null)
                {
                    if (playerAnim != null)
                        playerAnim.SetTrigger("Heal");  // <- GỌI Ở ĐÂY

                    playerHealth.AddHealth(effectValue);
                    Debug.Log($"Hồi {effectValue} HP cho Player");
                    RemoveFromStack(1);
                }
                else
                {
                    Debug.LogWarning("Không tìm thấy component Health trên Player");
                }
                break;

            default:
                Debug.Log("Item không có hiệu ứng hoặc chưa được định nghĩa.");
                break;
        }
    }
}
