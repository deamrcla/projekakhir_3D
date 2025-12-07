/*using UnityEngine;

public class Key : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player menyentuh key → key hilang
            Destroy(gameObject);
        }
    }
}
*/

using UnityEngine;

public class KeyItem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            KeyManager.Instance.AddKey();
            Destroy(gameObject); // kunci hilang
        }
    }
}
