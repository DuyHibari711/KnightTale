using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BagController : MonoBehaviour
{
    private ItemDictionary itemDictionary;
    public static BagController Instance { get; private set; }
    public GameObject bagPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefab;
    Dictionary<int, int> itemsCountCache = new();
    public event Action OnBagChanged;

    private void Awake()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, bagPanel.transform);
        }
    }

    private void Start()
    {
        RebuildItemCounts();
    }

    public void RebuildItemCounts() 
    {
        itemsCountCache.Clear();

        foreach (Transform slotTranform in bagPanel.transform) 
        {
            Slot slot = slotTranform.GetComponent<Slot>();
            if(slot.currentItem != null) 
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if(item != null) 
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.quantity;
                }
            }
        }
        OnBagChanged?.Invoke();
    }

    public Dictionary<int, int> GetItemCount() => itemsCountCache;

    public bool AddItem(GameObject itemPrefab) 
    {
        Item itemToAdd = itemPrefab.GetComponent<Item>();
        if (itemToAdd == null) return false;

        foreach(Transform slotTransfrom in bagPanel.transform) 
        {
            Slot slot = slotTransfrom.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null) 
            {
                Item slotItem = slot.currentItem.GetComponent<Item>();
                if (slotItem != null && slotItem.ID == itemToAdd.ID) 
                {
                    slotItem.AddToStack();
                    RebuildItemCounts();
                    return true;
                }
            }
        }

        foreach (Transform slotTransfrom in bagPanel.transform)
        {
            Slot slot = slotTransfrom.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                {
                    GameObject newItem = Instantiate(itemPrefab, slotTransfrom);
                    newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    slot.currentItem = newItem;
                    RebuildItemCounts();
                    return true;
                }
            }
        }

        Debug.Log("Bag is full!");
        return false;
    }


    public List<BagSaveData> GetBagItems() 
    {
        List<BagSaveData> bagData = new List<BagSaveData>();
        foreach(Transform slotTransform in bagPanel.transform) 
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null) 
            {
                Item item = slot.currentItem.GetComponent<Item>();
                bagData.Add(new BagSaveData { itemID = item.ID, slotIndex = slotTransform.GetSiblingIndex(), quantity = item.quantity});
            }
        }
        return bagData;
    }
    public void SetBagItems(List<BagSaveData> bagSaveData)
    {
        // KHÔNG Destroy slot nữa
        foreach (Transform slotTransform in bagPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Destroy(slot.currentItem);
                slot.currentItem = null;
            }
        }

        foreach (BagSaveData data in bagSaveData)
        {
            if (data.slotIndex < slotCount)
            {
                Transform slotTransform = bagPanel.transform.GetChild(data.slotIndex);
                Slot slot = slotTransform.GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);

                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slotTransform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    Item itemComponent = item.GetComponent<Item>();
                    if (itemComponent != null && data.quantity > 1)
                    {
                        itemComponent.quantity = data.quantity;
                        itemComponent.UpdateQuantityDisplay();
                    }
                    slot.currentItem = item;
                }
            }
        }

        RebuildItemCounts();
    }
}
