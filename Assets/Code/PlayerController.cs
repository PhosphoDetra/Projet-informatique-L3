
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
    private float limiteEcranX = 5.5f; //delimite l'écran
    private SpriteRenderer spriteRenderer; //pour afficher le bonhomme
    
    private float hauteurMaxAtteinte;//pour pouvoir comparer les scores des agent et leurs ddonner des reocmpenses


    private bool jetpackActif = false;

    public float vitesseJetpack = 10f; 
    public float dureeJetpack = 2f;

    //variable pour le tir
    public GameObject Projectile;
    public Transform BaseTir;
    private float espacementTempsTir = 0.5f; //délai entre chaque tir
    private float tempsTir = 0f;

    



    public float vitesseRotationCanon = 180f; //vitesse de rotation en degrés/seconde
    public float angleMinCanon = -60f;
    public float angleMaxCanon = 60f; 
    private float angleActuelCanon = 0f;



    [Header("Identifiant Unique pour la Sauvegarde")]
    public string agentID = ""; 
    
    //statistiques
    private PlayerStats mesStats;



    //vue que OnEpiosdeBegin se lance avant start cela peut causer des problemes donc on utilise Initialize pour etre sur que cela soit dans le bonne ordre
    public override void Initialize()
    {
        rb = GetComponent<Rigidbody2D>(); //recup le moteur physique pour le joueur
        spriteRenderer = GetComponent<SpriteRenderer>();//recup le sprite

        if (string.IsNullOrEmpty(agentID))
        {
            // Option A (Recommandée) : Utilise le nom de l'objet dans la hiérarchie (ex: "Doodle (1)", "Doodle (2)")
            agentID = gameObject.name;
        }

        mesStats = SaveManager.Load(agentID);//chargement des stat
    }

 

    void Update()
        {
            Vector2 position = transform.localPosition;

            //limite de la mort 
            if(transform.localPosition.y < -9f)//fixe
            {
                SetReward(-1f); //punit l'agent car mort (tomber)
                mesStats.mortParVide ++;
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


            if(position.y > 0f)
            {
                float deplacementY = position.y;
                position.y = 0f; // Bloque le joueur au centre

                AddReward(deplacementY); // L'IA est récompensée en continu pour son ascension

                if(spawner != null) spawner.MouvementPlatforme(deplacementY);
                if(scoreManager != null) scoreManager.AjouterScore(deplacementY);

                rb.position = new Vector2(transform.position.x, transform.parent.position.y);

            }

            if (rb != null)
            {
                Debug.Log($"[{gameObject.name}] Vitesse Total: {rb.linearVelocity.magnitude:F2} | X: {rb.linearVelocity.x:F2} | Y: {rb.linearVelocity.y:F2}");
            }
            if(jetpackActif)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, vitesseJetpack);
            }

            //met a jour la position
            transform.localPosition = position;

    
        }



    public override void OnEpisodeBegin()
    {
        mesStats.episodesJoues++;

        jetpackActif = false;
        StopAllCoroutines();

        //reset la physique du joueur
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        //remet le joueur a sa position initale
        transform.localPosition = new Vector3(0,-2f,0);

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

        sensor.AddObservation(rb.linearVelocity.y);
        //pour sa vitesse
        /*
        if (angleActuelCanon > 180f)
        {
            sensor.AddObservation((angleActuelCanon - 360f)/ 60f);
        }
        else
        {
            sensor.AddObservation(angleActuelCanon / 60f);
        }*/
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        //l'IA a trois choix 0= rien , 1 = gauche et 2 = droite
        int moveAction = actions.DiscreteActions[0];
        //l'IA a aussi le choix de tiré ou non 0= rien , 1 = tir, 
        int shootAction = actions.DiscreteActions[1];
        int turnAction = actions.DiscreteActions[2]; //0 = bouge pas ,1=canon vers la gauche , 2=canon vers la doite 
        //direction décider gauche ou droite en fonction du signe 
        float moveInput = 0f;
        if (moveAction == 0)
        {
            AddReward(0.001f);
        }
        else if (moveAction == 1) 
        {
            moveInput = -1f;
            spriteRenderer.flipX = true;
            mesStats.totalInputGauche ++;
        }
        else if (moveAction == 2) 
        {
            moveInput = 1f;
            spriteRenderer.flipX = false;
            mesStats.totalInputDroite ++;
            }

        RotationCanon(turnAction);

        if (shootAction == 1 && Time.time >= tempsTir)
        {
            Shoot();
            tempsTir = Time.time + espacementTempsTir;
            
           AddReward(-0.02f); //pour éviter les abus
        }

        


        rb.linearVelocity = new Vector2(moveInput * vitesse, rb.linearVelocity.y);
    }

    void Shoot()
    {
        mesStats.tirsTires++;
        //crée la balle au niveau du BaseTir
        GameObject proj = Instantiate(Projectile, BaseTir.position, BaseTir.rotation, transform.parent);
        Projectile projScript = proj.GetComponent<Projectile>();

        if (projScript != null)
        {
            projScript.tireur = this;
        }
    }

    void RotationCanon(int actionRotation)
    {
        float direction = 0f;
        if (actionRotation == 1) direction = 1f;  //gauche
        else if (actionRotation == 2) direction = -1f; //droite

        if (direction != 0f && BaseTir != null)
        {
            //nouvel angle
            angleActuelCanon += direction * vitesseRotationCanon * Time.deltaTime;
            angleActuelCanon = Mathf.Clamp(angleActuelCanon, angleMinCanon, angleMaxCanon);

            //axe Z local
            BaseTir.localRotation = Quaternion.Euler(0, 0, angleActuelCanon);
        }

    }

    public void RewardAlienKill()
    {
        AddReward(10.0f); // Donne une forte récompense à l'IA pour ce kill
        mesStats.aliensTues++;
        Academy.Instance.StatsRecorder.Add("Aliens/Tues", 1f, StatAggregationMethod.Sum);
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
        if (Keyboard.current.spaceKey.isPressed)
        {
            discreteActions[1] = 1; //tir
        }

        discreteActions[2] = 0;
        if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.aKey.isPressed) 
        {
            discreteActions[2] = 1; //tourner cannon a gauche
        }
        else if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.eKey.isPressed)
        {
            discreteActions[2] = 2;//tourner cannon a droite
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
    if (collision.gameObject.CompareTag("PlatformMarron"))
    {
        // 1. Est-ce que le joueur est en train de tomber ? (vitesse Y négative)
        bool isFalling = rb.linearVelocityY <= 0.1f;
        
        // 2. Est-ce que le contact s'est fait sur le DESSUS de la plateforme ?
        // (Une normale orientée vers le haut, c'est-à-dire > 0.5f)
        bool hitTop = collision.GetContact(0).normal.y > 0.5f;

        // Si et SEULEMENT SI le joueur tombe PAR-DESSUS le piège
        if (isFalling && hitTop) 
        {
            AddReward(-20.0f);
        }
    }else
    { 
        if(collision.gameObject.CompareTag("Platform") || 
            collision.gameObject.CompareTag("PlatformBleu") || 
            collision.gameObject.CompareTag("PlatformBlanc"))
            {
                bool isFalling = rb.linearVelocityY <= 0.1f;
                bool hitTop = collision.GetContact(0).normal.y > 0.5f;

                if (isFalling && hitTop) 
                {
                    mesStats.totalSauts ++;
                    float distanceCentre = Mathf.Abs(transform.localPosition.x - collision.transform.localPosition.x);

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

        if (collision.gameObject.CompareTag("Alien"))
        {
            SetReward(-1.0f);
            mesStats.mortParAlien ++;
            EndEpisode();
            return;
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

    void OnApplicationQuit()
        {
            // Sauvegarde avant de fermer le jeu
            SaveManager.Save(mesStats, agentID);
        }
}


