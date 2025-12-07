using UnityEngine;

public class KeyManager : MonoBehaviour
{
    public static KeyManager Instance;

    public int keysCollected = 0;

    private void Awake()
    {
        // Biar tidak double instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Dipanggil kalau player mengambil kunci
    public void AddKey()
    {
        keysCollected++;
        Debug.Log("Kunci terkumpul: " + keysCollected);
    }
}
