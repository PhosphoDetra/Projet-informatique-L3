using UnityEngine;
using TMPro;

public class ScoreController : MonoBehaviour
{
    public Transform player;

    private TMP_Text scoreTxt;

    public float score = 0.0f;
    private float scoreMax = 0.0f;

    void Awake()
    {
        scoreTxt = GetComponent<TMP_Text>();

        if (scoreTxt != null) 
        {
            UpdateScoreDisplay();
        }
    }

    public void AjouterScore(float points)
    {
        score += points;
        scoreMax = Mathf.Max(score, scoreMax);
        
        UpdateScoreDisplay();
    }

    public void ResetScore()
    {
        score = 0.0f;
        scoreMax = 0.0f;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreTxt != null) 
        {
            scoreTxt.text = "Score: " + Mathf.RoundToInt(scoreMax * 10.0f).ToString();
        }
    }
}