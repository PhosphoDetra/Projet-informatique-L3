using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    public float limiteEcranX = 7f;
    private float hauteurMaxEcran = 11.5f;
    public PlayerController tireur;

    private Vector3 depart;

    void Start()
    {
        depart = transform.localPosition;
    }

    void FixedUpdate()
    {
        float distance = speed * Time.fixedDeltaTime;

        // Teste tout le segment parcouru pendant ce pas, pas seulement l'arrivée
        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, transform.up, distance);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null && hit.collider.CompareTag("Alien"))
            {
                if (tireur != null) tireur.RewardAlienKill();
                Destroy(hit.collider.gameObject);
                Destroy(gameObject);
                return;//un seul kill par projectile
            }
        }

        transform.Translate(Vector3.up * distance);

        Vector3 delta = transform.localPosition - depart;
        if (Mathf.Abs(delta.x) > limiteEcranX || delta.y > hauteurMaxEcran)
        {
            Destroy(gameObject);
        }
    }
}