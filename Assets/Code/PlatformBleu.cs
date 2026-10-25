using UnityEngine;

public class PlatformBleu : MonoBehaviour
{
    public float jumpForce = 10f;
    public float limiteEcranX = 5f;
    private bool droite = true;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.relativeVelocity.y <= 0f)//si l'objet viens de haut 
        {
            Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();//recup le moteur physique du joueur

            if(rb != null)
            {
                Vector2 linearVelocity = rb.linearVelocity;
                linearVelocity.y = jumpForce;
                rb.linearVelocity = linearVelocity;
            }
        }
        

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        //bouge la platform de droite a gauche dans la limite du l'écran
        if(transform.localPosition.x >= limiteEcranX)
        {
            droite = false;
        }
        if(transform.localPosition.x < -limiteEcranX)
        {
            droite = true;
        }
        
        if(droite == true)
        {
            transform.localPosition = new Vector3(transform.localPosition.x+0.08f,transform.localPosition.y,transform.localPosition.z);
        }
        if(droite == false)
        {
            transform.localPosition = new Vector3(transform.localPosition.x-0.08f,transform.localPosition.y,transform.localPosition.z);
        }

        //si parfois la platform se retrouve en dessous d'un certain niveau elle est automatiquement détruite
        if(transform.localPosition.y < -8.0f)
        {
            Destroy(gameObject);
        }
    }
}
