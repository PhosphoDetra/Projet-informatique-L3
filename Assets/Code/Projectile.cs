using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    private float startY, startX;
    public PlayerController tireur;
    public float limiteEcranX = 7f;
    private float hauteurMaxEcran = 11.5f; 
   
    void Start()
    {
        startY = transform.localPosition.y;
        startX = transform.localPosition.x;
    }

    void Update()
    {
        // Avance vers le haut dans son repère local
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        // Correction : Distance correcte par rapport au point de départ horizontal
        if (Mathf.Abs(transform.localPosition.x - startX) > limiteEcranX)
        {
            Destroy(gameObject);
            return;
        }

        // Limite haute
        if (transform.localPosition.y - startY > hauteurMaxEcran)
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Alien"))
        {
            if (tireur != null)
            {
                tireur.RewardAlienKill();
            }

            Destroy(hitInfo.gameObject); // Détruit l'Alien
            Destroy(gameObject); // Détruit le projectile
        }
    }
}