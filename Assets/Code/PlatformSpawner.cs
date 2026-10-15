using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class PlatformSpawner : MonoBehaviour
{
    //appelle de nos différente platefrom
    public GameObject Platform;
    public GameObject PlatformBleu;
    public GameObject PlatformBlanc;
    public GameObject PlatformMarron;

    public float distanceMin = 1.5f;
    public float distanceMax = 3.0f;
    public float limiteEcranX = 5f;

    //public Camera localCamera;
    
    private float distancePlatformBase = -2.0f; //première plateform ici en -2

    private List<GameObject> LPlatforms = new List<GameObject>();

    private ScoreController scoreC;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreC = Object.FindAnyObjectByType<ScoreController>();
        for(int i = 0; i < 10; i++)
        {
            SpawnPlatform();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(distancePlatformBase < 10.0f)
        {
            SpawnPlatform();
        }

        for(int i = LPlatforms.Count - 1; i >= 0; i--)
        {
            GameObject plat = LPlatforms[i];

            //supprime les platforms définitivement si elle a deja été détruite
            if(plat == null)
            {
                LPlatforms.RemoveAt(i);
                continue;
            }
            //sécurité
            if(plat.transform.localPosition.y < -8.0f)
            {
                Destroy(plat);
                LPlatforms.RemoveAt(i);
            }
        }
    }

    void SpawnPlatform()
    {
        float rX = Random.Range(-limiteEcranX,limiteEcranX);
        distancePlatformBase += Random.Range(distanceMin,distanceMax);
        
        
        float scoreJ = scoreC.score;
        GameObject plateformeChoisie = RandomPlatform(scoreJ);
        GameObject newPlatform = Instantiate(plateformeChoisie, this.transform.parent);
        //crée un clone de notre platform a l'endroit crée aléatoirement selon nos conditions

        newPlatform.transform.localPosition = new Vector3(rX,distancePlatformBase, 0f);

        LPlatforms.Add(newPlatform);
        //ajout pour pouvoir s'en souvenir
    }


    GameObject RandomPlatform(float scoreJ)
    {   
        Debug.Log("Le Spawner a reçu le score : " + scoreJ);
        //choisit une palatform de manière aléatoire en fonction de l'avancer du joueur pour diversifier le jeux et la compléxiter
        int chance = Random.Range(1, 101);
        if(scoreJ < 50f)
        {
            return Platform;
        }else if(scoreJ < 100f)
        {
            if(chance <= 80)
            {
                return Platform;
            }
            else
            {
                return PlatformBleu;
            }
        }else if(scoreJ < 150f)
        {
            if(chance <= 70)
        {
            return Platform;
        }
        else if(chance <= 90)
        {
            return PlatformBleu;
        }
        else
        {
            return PlatformMarron;
        }
        }else
        {
            if(chance <= 65)
            {
                return Platform;
            }
            else if(chance <= 80)
            {
                return PlatformBleu;
            }
            else if(chance <= 90)
            {
                return PlatformMarron;
            }else
            {
                return PlatformBlanc;
            }
        }
    }
    public void MouvementPlatforme(float deplacementY)
    {
        foreach(GameObject plat in LPlatforms)
        {
            if(plat != null)
            {
                plat.transform.localPosition -= new Vector3(0,deplacementY,0);
            }
        }

        distancePlatformBase -= deplacementY;
    }

    public void ResetSpawner()
    {
        foreach (GameObject platform in LPlatforms)
        {
            if(platform != null)
        {
            Destroy(platform);
        }
        }
        LPlatforms.Clear(); // vide la liste

        distancePlatformBase = -2f;//reset la hauteur de la platform de base

        GameObject basePlatform = Instantiate(Platform,this.transform.parent);//la mets dans le bon clone

        basePlatform.transform.localPosition = new Vector3(0f, distancePlatformBase, 0f);

        LPlatforms.Add(basePlatform);

        

        for (int i = 0; i < 7; i++)
        {
        SpawnPlatform();//on s'occupe de faire spanw a nouveau les platform de l'écran de base
        }
    }
}
