using UnityEngine;
using UnityEngine.SceneManagement;

public class StageButton : MonoBehaviour
{
    // Masukkan nama scene melalui Inspector
    public string sceneName = "lock level";

    public void GoToLockLevel()
    {
        SceneManager.LoadScene(sceneName);
    }
}
