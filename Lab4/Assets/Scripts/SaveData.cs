using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int health;
    public int maxHealth;
    public int armor;
    public int score;
    public string sceneName;
    public float[] playerPosition;
    public List<string> inventoryIDs;
    public List<string> collectedPickupIDs;
    public string timestamp;
}
