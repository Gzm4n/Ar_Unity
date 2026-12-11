using UnityEngine;

public class Cookie : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player")) 
        { 
            Destroy(gameObject);        
        }
    }
}
