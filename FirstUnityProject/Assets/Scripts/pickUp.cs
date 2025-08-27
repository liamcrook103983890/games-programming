using UnityEngine;

public class pickUp : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Item picked up!");
            Destroy(gameObject); // Remove the item from the scene
        }
    }
}
