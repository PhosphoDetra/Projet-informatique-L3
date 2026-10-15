using UnityEngine;

public class PlatformBlanc : MonoBehaviour
{
    public float jumpForce = 10f;

    //varibales en charge de faire disparaitre la platform une fois toucher par le joueur
    private float vitesseEffacement = 3f;
    private SpriteRenderer monSpriteRenderer;
    private bool doitDisparaitre = false;



    void Start()
    {
        //composant qui obtient l'image
        monSpriteRenderer = GetComponent<SpriteRenderer>();
    }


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

            //active la disprission de la platfoerm et fait en sorte que même pendant l'animation elle ne puisse etre reutiliser par le joueur
            doitDisparaitre = true;
            GetComponent<Collider2D>().enabled = false;
        }
        

    }



    // Update is called once per frame
    void Update()
    {
        //si parfois la platform se retrouve en dessous d'un certain niveau elle est automatiquement détruite
        if(transform.localPosition.y < -8.0f)
        {
            Destroy(gameObject);
        }

        //une fois que le joueur touche la platform elle disparait en dimiunant en opacité
        if (doitDisparaitre)
        {
            Color couleurActuelle = monSpriteRenderer.color;
            couleurActuelle.a = couleurActuelle.a - (vitesseEffacement * Time.deltaTime);
            monSpriteRenderer.color = couleurActuelle;
            //une fois l'opacité a 0 ont peut le detruire officiellement
            if (couleurActuelle.a <= 0f)
                {
                    Destroy(gameObject);
                }
        }
        
    }
}
