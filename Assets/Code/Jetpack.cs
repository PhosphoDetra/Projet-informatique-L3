using UnityEngine;

public class Jetpack : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            PlayerController Player = collision.GetComponent<PlayerController>();

            if(Player != null)
            {
                Player.ActiverJetpack();
            }
            Destroy(gameObject);
        }
        
    }
}

