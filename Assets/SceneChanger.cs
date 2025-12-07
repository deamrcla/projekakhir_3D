using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string targetScene = "lock";

    public void PlayGame()
    {
        SceneManager.LoadScene(targetScene);
    }
}
