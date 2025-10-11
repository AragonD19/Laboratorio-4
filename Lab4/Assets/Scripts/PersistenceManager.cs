using UnityEngine;
using System.IO;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Linq;

public class PersistenceManager : MonoBehaviour
{
    public static PersistenceManager Instance;

    public PlayerStats playerStats;
    public ScoreManager scoreManager;
    public InventoryUI inventoryUI;
    public Transform playerTransform;

    public string saveFileName = "savegame.json";
    public bool autoLoadOnStart = false;
    public bool autoSaveOnCollect = false;


    private HashSet<string> collectedIds = new HashSet<string>();

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }
    }

    private void Start()
    {
        if (autoLoadOnStart) Load();
    }

    string GetPath() => Path.Combine(Application.persistentDataPath, saveFileName);

    public void Save()
    {
        var data = new SaveData();
        data.health = playerStats.currentHealth;
        data.maxHealth = playerStats.maxHealth;
        data.armor = playerStats.armor;
        data.score = scoreManager.GetScore();
        var pos = playerTransform.position;
        data.playerPosition = new float[] { pos.x, pos.y, pos.z };
        data.sceneName = SceneManager.GetActiveScene().name;
        data.inventoryIDs = inventoryUI.GetAllItemIDs();
        data.collectedPickupIDs = collectedIds.ToList();
        data.timestamp = DateTime.UtcNow.ToString("o");

        string json = JsonUtility.ToJson(data, true);
        try
        {
            File.WriteAllText(GetPath(), json);
            Debug.Log($"PersistenceManager: Guardado exitoso -> {GetPath()}");
        }
        catch (Exception e)
        {
            Debug.LogError("PersistenceManager: Error al guardar -> " + e.Message);
        }
    }

    public bool Load()
    {
        string path = GetPath();
        if (!File.Exists(path))
        {
            Debug.LogWarning("PersistenceManager: No se encontró archivo de guardado.");
            return false;
        }

        try
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null)
            {
                Debug.LogError("PersistenceManager: JSON inválido o malformado.");
                return false;
            }

            ApplySaveData(data);
            Debug.Log("PersistenceManager: Carga exitosa.");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("PersistenceManager: Error al cargar -> " + e.Message);
            return false;
        }
    }

    private void ApplySaveData(SaveData data)
    {

        playerStats.maxHealth = data.maxHealth;
        playerStats.currentHealth = Mathf.Clamp(data.health, 0, data.maxHealth);
        playerStats.armor = data.armor;


        scoreManager.SetScore(data.score);


        inventoryUI.ClearAll();
        if (data.inventoryIDs != null)
        {
            foreach (var id in data.inventoryIDs)
                inventoryUI.AddItemByID(id);
        }


        collectedIds.Clear();
        if (data.collectedPickupIDs != null)
            foreach (var id in data.collectedPickupIDs) collectedIds.Add(id);


        if (data.playerPosition != null && data.playerPosition.Length == 3)
        {
            Vector3 savedPos = new Vector3(data.playerPosition[0], data.playerPosition[1], data.playerPosition[2]);
            StartCoroutine(ApplyPlayerPositionNextFrame(savedPos));
        }


        RemoveCollectedPickupsFromScene();
    }


    private System.Collections.IEnumerator ApplyPlayerPositionNextFrame(Vector3 pos)
    {

        yield return null;


        var cc = playerTransform.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerTransform.position = pos;


        yield return null;

        if (cc != null) cc.enabled = true;
    }


    private void RemoveCollectedPickupsFromScene()
    {
        var pickups = FindObjectsOfType<PickupBase>();
        foreach (var p in pickups)
        {
            if (p.data == null) continue;
            if (string.IsNullOrEmpty(p.data.id)) continue;

            if (collectedIds.Contains(p.data.id))
            {

                Destroy(p.gameObject);

            }
        }
    }

    public void DeleteSave()
    {
        string path = GetPath();
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("PersistenceManager: Save borrado.");
        }
    }

    public bool SaveExists() => File.Exists(GetPath());

    public void RegisterCollected(string id)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (!collectedIds.Contains(id)) collectedIds.Add(id);

        if (autoSaveOnCollect) Save();
    }

    public void UnregisterCollected(string id)
    {
        if (collectedIds.Contains(id)) collectedIds.Remove(id);
    }

    public List<string> GetCollectedIds() => collectedIds.ToList();
}
