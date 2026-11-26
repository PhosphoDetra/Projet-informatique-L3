using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;

public class PlatformSpawner : MonoBehaviour
{
    //appelle de nos différente platefrom
    public GameObject Platform;
    public GameObject PlatformBleu;
    public GameObject PlatformBlanc;
    public GameObject PlatformMarron;

    public GameObject prefabAlien;
    public float chanceAlien = 1f; //2% 

    private float currentChanceAlien = 0f;

    private float alienHauteurVerticalOffset = 1.0f; //hauteur par dessus la platfoerm

    public GameObject prefabJetpack; 
    public float chanceJetpack = 1.0f;// = 2%

    public float distanceMin = 0.5f;
    public float distanceMax = 1.5f;
    public float limiteEcranX = 5f;
    private float hauteurMaxEcran = 11.5f; 
    private float distancePlatformBase = -2.0f; //première plateform ici en -2

    private GameObject dernierePlateformeCree;

    private List<GameObject> LPlatforms = new List<GameObject>();

    private ScoreController scoreC;

    //ce lance de force avant tous le reste pour éviter tous probleme de mémoire par la suite avec les platformes
    void Awake()
    {
        //depuis le ScoreController de sont propre environnement
        scoreC = transform.parent.GetComponentInChildren<ScoreController>();
  
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        while (distancePlatformBase < hauteurMaxEcran)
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
        
        if (scoreC == null)
        {
            scoreC = transform.parent.GetComponentInChildren<ScoreController>();
        }

        float scoreJ = 0f;

        if (scoreC != null)
        {
            scoreJ = scoreC.score;
        }

        GameObject plateformeChoisie = RandomPlatform(scoreJ);

        GameObject newPlatform = Instantiate(plateformeChoisie, transform);
        newPlatform.transform.localPosition = new Vector3(rX, distancePlatformBase, 0f);

        LPlatforms.Add(newPlatform);
        //ajout pour pouvoir s'en souvenir

        
        if(plateformeChoisie != PlatformMarron)
        {
            float chanceBonus = Random.Range(0f, 100f);
            Vector3 parentScale = newPlatform.transform.localScale;
            //actuallise la difficulter pour l'alien 
            if (chanceBonus <= chanceJetpack)
            {
                GameObject jetpack = Instantiate(prefabJetpack, newPlatform.transform);
                jetpack.transform.localPosition = new Vector3(0f, 0.8f, 0f);
                jetpack.transform.localScale = new Vector3(3f / parentScale.x, 3f / parentScale.y, 3f / parentScale.z);
            }
            else if (chanceBonus <= chanceJetpack + currentChanceAlien + chanceAlien)//chanceAlien est une valeur fix et current lié au curriculum learning
            {
                GameObject alien = Instantiate(prefabAlien, newPlatform.transform);
                alien.transform.localPosition = new Vector3(0f, alienHauteurVerticalOffset, 0f);
                alien.transform.localScale = new Vector3(1.5f / parentScale.x, 1.5f / parentScale.y, 1.5f / parentScale.z);
            }

        }
    }


GameObject RandomPlatform(float scoreJ)
{
    // On tire un nombre entre 1 et 100 pour gérer nos pourcentages
    int chance = Random.Range(1, 101);
    GameObject choix = Platform; // Sécurité par défaut

    if (scoreJ < 40f)
    {
        // PAYSAGE 1 (0 à 40) : Apprentissage pur. 
        // 100% Vert.
        choix = Platform; 
    }
    else if (scoreJ < 80f)
    {
        // PAYSAGE 2 (40 à 80) : Initiation au mouvement. 
        // 90% Vert, 10% Bleu.
        if (chance <= 90) choix = Platform;
        else choix = PlatformBleu;
    }
    else if (scoreJ < 120f)
    {
        // PAYSAGE 3 (80 à 120) : On augmente la mobilité. 
        // 80% Vert, 20% Bleu.
        if (chance <= 80) choix = Platform;
        else choix = PlatformBleu;
    }
    else if (scoreJ < 160f)
    {
        // PAYSAGE 4 (120 à 160) : Initiation aux pièges mortels.
        // 75% Vert, 20% Bleu, 5% Marron. (Juste assez pour apprendre à l'esquiver)
        if (chance <= 75) choix = Platform;
        else if (chance <= 95) choix = PlatformBleu;
        else choix = PlatformMarron; 
    }
    else if (scoreJ < 200f)
    {
        // PAYSAGE 5 (160 à 200) : Augmentation des pièges.
        // 70% Vert, 20% Bleu, 10% Marron.
        if (chance <= 70) choix = Platform;
        else if (chance <= 90) choix = PlatformBleu;
        else choix = PlatformMarron;
    }
    else if (scoreJ < 250f)
    {
        // PAYSAGE 6 (200 à 250) : Initiation aux plateformes qui disparaissent.
        // 60% Vert, 25% Bleu, 10% Marron, 5% Blanc.
        if (chance <= 60) choix = Platform;
        else if (chance <= 85) choix = PlatformBleu;
        else if (chance <= 95) choix = PlatformMarron;
        else choix = PlatformBlanc;
    }
    else
    {
        // PAYSAGE 7 (250+) : Mode Expert.
        // 50% Vert, 25% Bleu, 15% Marron, 10% Blanc.
        if (chance <= 50) choix = Platform;
        else if (chance <= 75) choix = PlatformBleu;
        else if (chance <= 90) choix = PlatformMarron;
        else choix = PlatformBlanc;
    }

    if (choix == PlatformMarron && dernierePlateformeCree == PlatformMarron)
    {
        //pour éviter plusieurs platfomr marron a la suite qui renderais l'ascension impossible
        choix = Platform; 
    }

    dernierePlateformeCree = choix;

    // Sécurité anti-crash si une case de l'inspecteur n'est pas remplie
    return (choix != null) ? choix : Platform;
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

    public void UpdateCurriculumParameters()
    {
        if (Academy.IsInitialized)
        {
            currentChanceAlien = Academy.Instance.EnvironmentParameters.GetWithDefault("alien_spawn_chance", 0f);
        }
    }

    public void ResetSpawner()
    {

        UpdateCurriculumParameters();

        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        LPlatforms.Clear(); // vide la liste

        transform.localPosition = Vector3.zero;
        dernierePlateformeCree = null;
        distancePlatformBase = -2f;

        GameObject basePlatform = Instantiate(Platform, transform);
        basePlatform.transform.localPosition = new Vector3(0f, distancePlatformBase, 0f);
        LPlatforms.Add(basePlatform);

        int limiteSecurite = 0;
        while (distancePlatformBase < hauteurMaxEcran && limiteSecurite < 50)
        {
            SpawnPlatform();
            limiteSecurite++;
        }
    }
}
