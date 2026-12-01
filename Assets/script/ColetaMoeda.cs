using UnityEngine;

public class ColetaMoeda : MonoBehaviour
{
    
    void OnTriggerEnter2D(Collider2D outro) 
    {
        if (outro.CompareTag("Player")) {
            Debug.Log("Moeda coletada");
            Destroy(gameObject);
        }
    }
}