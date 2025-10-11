using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    public Transform inventoryPanel;
    public GameObject inventorySlotPrefab;
    public List<PickupData> allPickupData = new List<PickupData>();

    private List<PickupData> items = new List<PickupData>();
    private Dictionary<PickupData, GameObject> itemSlots = new Dictionary<PickupData, GameObject>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Si no se llenó en inspector, cargamos automáticamente desde Resources
        if (allPickupData == null || allPickupData.Count == 0)
        {
            var loaded = Resources.LoadAll<PickupData>("Pickups");
            if (loaded != null && loaded.Length > 0)
                allPickupData = loaded.ToList();
        }
    }

    public void AddItem(PickupData data)
    {
        if (data == null) return;
        if (!items.Contains(data))
        {
            items.Add(data);
            GameObject slot = Instantiate(inventorySlotPrefab, inventoryPanel);

            var iconImage = slot.transform.Find("Icon")?.GetComponent<Image>();
            var nameText = slot.transform.Find("Name")?.GetComponent<UnityEngine.UI.Text>();

            if (iconImage != null && data.icon != null)
                iconImage.sprite = data.icon;
            else if (iconImage == null)
                Debug.LogWarning("InventorySlot prefab necesita un hijo llamado 'Icon' con componente Image");

            if (nameText != null)
                nameText.text = data.pickupName;
            else
                Debug.LogWarning("InventorySlot prefab necesita un hijo llamado 'Name' con componente Text");

            itemSlots[data] = slot;
        }
    }

    public void AddItemByID(string id)
    {
        var pd = GetPickupDataByID(id);
        if (pd == null)
        {
            Debug.LogWarning($"InventoryUI: no se encontró PickupData con id '{id}'");
            return;
        }
        AddItem(pd);
    }

    public PickupData GetPickupDataByID(string id) => allPickupData.FirstOrDefault(p => p != null && p.id == id);

    public List<string> GetAllItemIDs() => items.Where(i => i != null && !string.IsNullOrEmpty(i.id)).Select(i => i.id).ToList();

    public bool HasItemByID(string id) => items.Any(i => i != null && i.id == id);

    public void RemoveItemByID(string id)
    {
        var pd = items.FirstOrDefault(p => p != null && p.id == id);
        if (pd != null) RemoveItem(pd);
    }

    public void RemoveItem(PickupData data)
    {
        if (items.Contains(data))
        {
            items.Remove(data);
            if (itemSlots.ContainsKey(data))
            {
                Destroy(itemSlots[data]);
                itemSlots.Remove(data);
            }
        }
    }

    public void ClearAll()
    {
        foreach (var kv in itemSlots.Values) Destroy(kv);
        itemSlots.Clear();
        items.Clear();
    }
}
