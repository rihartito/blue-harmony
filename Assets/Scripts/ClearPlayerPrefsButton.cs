using UnityEngine;

public class ClearPlayerPrefsButton : MonoBehaviour
{
    [ContextMenu("Clear All PlayerPrefs")]
    public void ClearAllPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("All PlayerPrefs cleared!");
    }

    [ContextMenu("Clear Health Bar Settings")]
    public void ClearHealthBarSettings()
    {
        PlayerPrefs.DeleteKey("PlayerHealthBar_X");
        PlayerPrefs.DeleteKey("PlayerHealthBar_Y");
        PlayerPrefs.DeleteKey("PlayerHealthBar_W");
        PlayerPrefs.DeleteKey("PlayerHealthBar_H");
        PlayerPrefs.DeleteKey("PlayerTrashBar_X");
        PlayerPrefs.DeleteKey("PlayerTrashBar_Y");
        PlayerPrefs.DeleteKey("PlayerTrashBar_W");
        PlayerPrefs.DeleteKey("PlayerTrashBar_H");
        PlayerPrefs.DeleteKey("PlayerBar_Font");
        PlayerPrefs.DeleteKey("PlayerBar_MaxTrash");
        PlayerPrefs.Save();
        Debug.Log("Health bar settings cleared!");
    }
}
