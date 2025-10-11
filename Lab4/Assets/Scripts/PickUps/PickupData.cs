using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif


[CreateAssetMenu(fileName = "NewPickup", menuName = "Pickups/New Pickup")]
public class PickupData : ScriptableObject
{
    [Tooltip("ID único. Genera uno desde el menú contextual (Generate ID)")]
    public string id;
    public string pickupName;
    public Sprite icon;
    public PickupEffectType effectType;
    public int value;

#if UNITY_EDITOR
    [ContextMenu("Generate ID")]
    private void GenerateID()
    {
        id = System.Guid.NewGuid().ToString();
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }
#endif
}

public enum PickupEffectType
{
    Heal,
    Damage,
    AddScore,
    Unlock,
    AddArmor,
    None
}
