/*using UnityEngine;
using UnityEngine.SceneManagement;

public class FrameDoor : MonoBehaviour
{
    [SerializeField] private string level2 = "level2";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(level2);
        }
    }
}
*/

using UnityEngine;
using UnityEngine.SceneManagement;

public class FrameDoor : MonoBehaviour
{
    [SerializeField] private string targetScene = "lock level"; // scene yang dituju

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        string currentScene = SceneManager.GetActiveScene().name;
        int requiredKeys = GetRequiredKeys(currentScene);

        // Jika jumlah kunci cukup → pindah scene
        if (KeyManager.Instance.keysCollected >= requiredKeys)
        {
            SceneManager.LoadScene(targetScene);
        }
        else
        {
            // Kalau tidak cukup → tampil pesan
            Debug.Log($"Kamu butuh {requiredKeys} kunci untuk masuk ke portal ini!");
        }
    }

    // Menentukan kunci yang dibutuhkan per level
    private int GetRequiredKeys(string sceneName)
    {
        switch (sceneName)
        {
            case "coba":
                return 5;

            case "level2fix":
                return 8;

            default:
                return 0;
        }
    }
}
// ← tidak ada koma setelah ini
