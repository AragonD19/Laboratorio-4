using UnityEngine;

public class SaveLoadUI : MonoBehaviour
{
    public PersistenceManager pm;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F5)) pm.Save();
        if (Input.GetKeyDown(KeyCode.F9)) pm.Load();
        if (Input.GetKeyDown(KeyCode.Delete)) pm.DeleteSave();
    }
}
