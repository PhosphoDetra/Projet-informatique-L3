using UnityEngine;

public class PlatformMarron : MonoBehaviour
{
    //on remplace par ce sprite une fois que le joueur a toucher cette personne
    public Sprite imagePlateformeCassee;

    //varibales en charge de faire tomber la platform une fois toucher par le joueur
    private SpriteRenderer monSpriteRenderer;
    private bool doitTomber = false;



    void Awake()
    {
        //composant qui obtient l'image
        monSpriteRenderer = GetComponent<SpriteRenderer>();
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>() != null)
        {
            if(collision.relativeVelocity.y <= 0f)//si l'objet viens de haut 
            {
                if (monSpriteRenderer != null)
                    {
                        monSpriteRenderer.sprite = imagePlateformeCassee;
                    }
                //la platfoerm tombe et le joueur passe donc attraver 
                doitTomber = true;
                GetComponent<Collider2D>().enabled = false;
                gameObject.tag = "Untagged";
            }
        }
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        //si parfois la platform se retrouve en dessous d'un certain niveau elle est automatiquement détruite
        if(transform.localPosition.y < -8.0f)
        {
            Destroy(gameObject);
        }

        //une fois que le joueur touche la platform elle disparait en dimiunant en opacité
        if (doitTomber)
        {
            transform.localPosition = new Vector3(transform.localPosition.x,transform.localPosition.y-0.05f,transform.localPosition.z);
        }
    }
}
