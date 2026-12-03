
using UnityEngine;
using UnityEngine.InputSystem;

//bibli pour les stats 
using System.Collections;
using System.Collections.Generic;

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
    

    private Rigidbody2D rb;//corps physique de joueur 
    private float limiteEcranX = 5.5f; //delimite l'écran
    private SpriteRenderer spriteRenderer; //pour afficher le bonhomme
    
    private float hauteurMaxAtteinte;//pour pouvoir comparer les scores des agent et leurs ddonner des reocmpenses (plus utiliser)


    //info du jetpack
    private bool jetpackActif = false;
    public float vitesseJetpack = 10f; 
    public float dureeJetpack = 2f;

    //variable pour le tir
    public GameObject Projectile;
    public Transform BaseTir;
    private float espacementTempsTir = 0.5f; //délai entre chaque tir
    private float tempsTir = 0f;

    


    //varibale cannon
    public float vitesseRotationCanon = 180f; //vitesse de rotation en degrés/seconde
    public float angleMinCanon = -60f;
    public float angleMaxCanon = 60f; 
    private float angleActuelCanon = 0f;



    [Header("Identifiant Unique pour la Sauvegarde")]
    public string agentID = ""; 
    
    //statistiques tensorboard
    private PlayerStats mesStats;

    private const string CauseVide = "vide";
    private const string CauseAlien = "alien";

    //évite de terminer / compter deux fois le même épisode
    private bool episodeTermine = false;

    //compteurs remis à zéro à chaque épisode
    private int tirsEpisode;
    private int killsEpisode;
    private int marronTouches;
    private int jetpackPris;
    private int atterrissages;
    private int atterrissagesCentre;

    //récompense cumulée par source, pour voir d'où vient la récompense de l'agent
    private readonly Dictionary<string, float> rewardParSource = new Dictionary<string, float>();



    
    void Awake()
    {
        // Garanti d'être exécuté avant tout Update()
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    //vue que OnEpiosdeBegin se lance avant start cela peut causer des problemes donc on utilise Initialize pour etre sur que cela soit dans le bonne ordre
    public override void Initialize()
    {
        if (string.IsNullOrEmpty(agentID))
        //code IA 
        {
            int indexClone = (transform.parent != null) ? transform.parent.GetSiblingIndex() : 0;
            agentID = $"{gameObject.name}_{indexClone}";
        }

        mesStats = SaveManager.Load(agentID);

        // Sécurité indispensable si aucun fichier de sauvegarde n'existe encore
        if (mesStats == null)
        {
            mesStats = new PlayerStats();
        }
    }

 

    void Update()
        {
            if (rb == null) return;
            if (episodeTermine) return;

            Vector2 position = transform.localPosition;

            //limite de la mort 
            if(transform.localPosition.y < -9f)//fixe
            {

                TerminerEpisode(CauseVide);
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
                position.y = 0f; //Bloque le joueur au centre

                Rew(deplacementY, "Hauteur"); //L'IA est récompensée en continu pour son ascension

                if(spawner != null) spawner.MouvementPlatforme(deplacementY);
                if(scoreManager != null) scoreManager.AjouterScore(deplacementY);

                rb.position = new Vector2(transform.position.x, transform.parent.position.y);

            }
            /*
            if (rb != null)
            {
                Debug.Log($"[{gameObject.name}] Vitesse Total: {rb.linearVelocity.magnitude:F2} | X: {rb.linearVelocity.x:F2} | Y: {rb.linearVelocity.y:F2}");
            }*/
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

        //remise à zéro des stats de l'épisode
        episodeTermine = false;
        tirsEpisode = 0;
        killsEpisode = 0;
        marronTouches = 0;
        jetpackPris = 0;
        atterrissages = 0;
        atterrissagesCentre = 0;
        rewardParSource.Clear();

        //remise à zéro du canon
        angleActuelCanon = 0f;
        if (BaseTir != null) 
        {
            BaseTir.localRotation = Quaternion.identity;
        }
        tempsTir = 0f;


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
            Rew(0.001f, "Immobile");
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
        EnregistrerStatsAction(moveAction, turnAction);

        if (shootAction == 1 && Time.time >= tempsTir)
        {
            Shoot();
            tempsTir = Time.time + espacementTempsTir;
            
           Rew(-0.02f, "PenaliteTir"); //pour éviter les abus
        }

        rb.linearVelocity = new Vector2(moveInput * vitesse, rb.linearVelocity.y);
    }

    void Shoot()
    {
        mesStats.tirsTires++;
        tirsEpisode++;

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
        Rew(10.0f, "Kill"); // Donne une forte récompense à l'IA pour ce kill
        killsEpisode++;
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
        if (episodeTermine) return;

        if (collision.gameObject.CompareTag("PlatformMarron"))
        {
            //le joueur est en train de tomber ? (vitesse Y negative)
            bool isFalling = rb.linearVelocityY <= 0.1f;
            
            //le contact s'est fait par le dussus de la plateforme ?
            bool hitTop = collision.GetContact(0).normal.y > 0.5f;

            // Ssi le joueur tombe pa dessus le piège
            if (isFalling && hitTop) 
            {
                marronTouches++;
                Rew(-20.0f, "Marron");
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
                        atterrissages++;

                        float distanceCentre = Mathf.Abs(transform.localPosition.x - collision.transform.localPosition.x);

                        //si bien au centre
                        if(distanceCentre < 0.15f)
                        {
                            Rew(0.5f, "Atterrissage");//bien
                        }
                        else if (distanceCentre < 0.4f)
                        {
                            Rew(0.1f, "Atterrissage"); //ok
                        }
                        else 
                        {
                            Rew(-0.05f, "Atterrissage"); //pour éviter qu'il frole les bords
                        }
                    }
                }
            }

            if (collision.gameObject.CompareTag("Alien"))
            {
                TerminerEpisode(CauseAlien);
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
            //sauvegarde avant de fermer le jeu
            SaveManager.Save(mesStats, agentID);
        }




    //fonction pou les stats de tensor 

    //AddReward + mémorisation de la source
    void Rew(float valeur, string source)
    {
        AddReward(valeur);
        Noter(source, valeur);
    }

    void Noter(string source, float valeur)
    {
        rewardParSource.TryGetValue(source, out float actuel);
        rewardParSource[source] = actuel + valeur;
    }

    //point unique de fin d'épisode : évite les doublons de EndEpisode et de stats
    void TerminerEpisode(string cause)
    {
        if (episodeTermine) return;
        episodeTermine = true;

        SetReward(-1f); //punit l'agent (chute ou alien)
        Noter("Mort", -1f);

        if (cause == CauseVide) mesStats.mortParVide++;
        else if (cause == CauseAlien) mesStats.mortParAlien++;

        EnvoyerStatsEpisode(cause);
        EndEpisode(); //cut de la partie qui redemarre OnEpisodeBegin
    }

    //stats envoyées une seule fois par épisode juste avant EndEpisode()
    void EnvoyerStatsEpisode(string cause)
    {
        var s = Academy.Instance.StatsRecorder;

        s.Add("Jeu/ScoreFinal", scoreManager != null ? scoreManager.score : 0f);

        s.Add("Mort/Vide", cause == CauseVide ? 1f : 0f);
        s.Add("Mort/Alien", cause == CauseAlien ? 1f : 0f);

        s.Add("Tir/TirsParEpisode", tirsEpisode);
        s.Add("Tir/KillsParEpisode", killsEpisode);
        if (tirsEpisode > 0)
            s.Add("Tir/Precision", (float)killsEpisode / tirsEpisode);

        s.Add("Piege/MarronTouche", marronTouches);
        s.Add("Jetpack/Pris", jetpackPris);

        if (atterrissages > 0)
            s.Add("Plateforme/AtterrissageCentre", (float)atterrissagesCentre / atterrissages);

        foreach (var kv in rewardParSource)
            s.Add("Reward/" + kv.Key, kv.Value);
    }

    //stats envoyées à chaque pas de décision
    void EnregistrerStatsAction(int moveAction, int turnAction)
    {
        var s = Academy.Instance.StatsRecorder;

        s.Add("Mouvement/Gauche", moveAction == 1 ? 1f : 0f);
        s.Add("Mouvement/Droite", moveAction == 2 ? 1f : 0f);
        s.Add("Mouvement/Immobile", moveAction == 0 ? 1f : 0f);

        s.Add("Canon/ActionGauche", turnAction == 1 ? 1f : 0f);
        s.Add("Canon/ActionDroite", turnAction == 2 ? 1f : 0f);
        s.Add("Canon/Angle", angleActuelCanon, StatAggregationMethod.Histogram);
    }
}


