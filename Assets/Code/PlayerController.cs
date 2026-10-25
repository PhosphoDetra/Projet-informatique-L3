
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

//package pour l'IA
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;


[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : Agent
{
    public float vitesse = 8f;
    public PlatformSpawner spawner;
    public ScoreController scoreManager;
    //public Camera localCamera;
    

    private Rigidbody2D rb;
    private float limiteEcranX = 5f; //delimite l'écran
    private SpriteRenderer spriteRenderer; //pour afficher le bonhomme
    
    private float hauteurMaxAtteinte;//pour pouvoir comparer les scores des agent et leurs ddonner des reocmpenses


    private bool jetpackActif = false;

    public float vitesseJetpack = 10f; 
    public float dureeJetpack = 2f;

    //vue que OnEpiosdeBegin se lance avant start cela peut causer des problemes donc on utilise Initialize pour etre sur que cela soit dans le bonne ordre
    public override void Initialize()
    {
        rb = GetComponent<Rigidbody2D>(); //recup le moteur physique pour le joueur
        spriteRenderer = GetComponent<SpriteRenderer>();//recup le sprite
    }

 

    void Update()
        {
            Vector2 position = transform.localPosition;

            //limite de la mort 
            if(transform.localPosition.y < -6.5f)//fixe
            {
                SetReward(-1f); //punit l'agent car mort (tomber)
                EndEpisode(); //cut de la partie qui redemarre OnEpisodeBegin
                return;

            }

            // Si le joueur sort par la droite, il réapparaît à gauche
            if (position.x > limiteEcranX)
            {
                position.x = -limiteEcranX;
            }
            // Si le joueur sort par la gauche, il réapparaît à droite
            else if (position.x < -limiteEcranX)
            {
                position.x = limiteEcranX;
            }

            //si le joueur depasse le centre de l'écran
            if(position.y > 0f)
            {
                float deplacementY = position.y;
                position.y = 0f;

                AddReward(deplacementY); //recompense car il monte

                if(spawner != null)
                {
                    spawner.MouvementPlatforme(deplacementY);//on fait descendre le monde
                }

                if(scoreManager != null)
                {
                    scoreManager.AjouterScore(deplacementY);
                }
            }

            if (transform.localPosition.y > hauteurMaxAtteinte)
            {
                //pn calcule la petite différence de hauteur
                float difference = transform.localPosition.y - hauteurMaxAtteinte;
                
                //pn lui donne une micro-récompense pour ce progré
                AddReward(difference * 0.1f);
                
                //pn met a jour son nouveau record
                hauteurMaxAtteinte = transform.localPosition.y;
            }

            
            if(jetpackActif)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, vitesseJetpack);
            }

            // Met à jour la position
            transform.localPosition = position;

    
        }



    public override void OnEpisodeBegin()
    {
        jetpackActif = false;
        StopAllCoroutines();

        //remet le joueur a sa position initale
        transform.localPosition = new Vector3(0,0,0);
        rb.linearVelocity = Vector3.zero;

        hauteurMaxAtteinte = transform.localPosition.y;

        if(scoreManager != null) scoreManager.ResetScore();

        if(spawner != null)
        {
            spawner.ResetSpawner();//recree l'environnement de 0
        }

        
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        //envoie des variables 

        sensor.AddObservation(transform.localPosition.x);
        sensor.AddObservation(transform.localPosition.y);
        //pour la position x et y 

        sensor.AddObservation(rb.linearVelocityY);
        //pour sa vitesse
    
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        //l'IA a trois choix 0= rien , 1 = gauche et 2 = droite
        int moveAction = actions.DiscreteActions[0];
        //direction décider gauche ou droite en fonction du signe 
        float moveInput = 0f;
        if (moveAction == 0)
        {
            AddReward(0.001f);
        }
        if (moveAction == 1) 
        {
            moveInput = -1f;
            spriteRenderer.flipX = true;
        }
        if (moveAction == 2) 
        {
            moveInput = 1f;
            spriteRenderer.flipX = false;
            }

        rb.linearVelocity = new Vector2(moveInput * vitesse, rb.linearVelocityY);
        
    }


    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActions = actionsOut.DiscreteActions;
        discreteActions[0] = 0; // on ne fait rien

        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.qKey.isPressed)
        {
            discreteActions[0] = 1; //gauche
        }
        else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            discreteActions[0] = 2; //droite
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
    Rigidbody2D rb = GetComponent<Rigidbody2D>(); 

    if (collision.gameObject.CompareTag("PlatformMarron"))
    {
        // 1. Est-ce que le joueur est en train de tomber ? (vitesse Y négative)
        bool isFalling = rb.linearVelocityY <= 0.1f;
        
        // 2. Est-ce que le contact s'est fait sur le DESSUS de la plateforme ?
        // (Une normale orientée vers le haut, c'est-à-dire > 0.5f)
        bool hitTop = collision.contacts[0].normal.y > 0.5f;

        // Si et SEULEMENT SI le joueur tombe PAR-DESSUS le piège
        if (isFalling && hitTop) 
        {
            AddReward(-20.0f);
        }
    }
        else
        {
            if(collision.gameObject.CompareTag("Platform") || 
                collision.gameObject.CompareTag("PlatformBleu") || 
                collision.gameObject.CompareTag("PlatformBlanc"))
            {
                bool isFalling = rb.linearVelocityY <= 0.1f;
                bool hitTop = collision.contacts[0].normal.y > 0.5f;

                if (isFalling && hitTop) 
                {
                
                    float distanceCentre = Mathf.Abs(transform.position.x - collision.transform.position.x);

                    //si bien au centre
                    if(distanceCentre < 0.15f)
                    {
                    AddReward(0.5f); 
                    }
                    else if (distanceCentre < 0.4f)
                    {
                    AddReward(0.1f); //ok
                    }
                    else 
                    {
                        AddReward(-0.05f); //pour éviter qu'il frole les bords
                    }
                }
                }
        }
    }

    public void ActiverJetpack()
    {
        StartCoroutine(SequenceJetpack());
    }

    IEnumerator SequenceJetpack()
    {
        jetpackActif = true;
        yield return new WaitForSeconds(dureeJetpack);
        jetpackActif = false;
    }

}


