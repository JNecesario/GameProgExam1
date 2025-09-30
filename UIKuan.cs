using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIKuan : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text deathText;

    ScoreTracker tracker;
    void Start()
    {
        
        tracker = FindObjectOfType<ScoreTracker>();
        if (tracker != null)
        {
            if (scoreText != null)
                scoreText.text = $"Score: {tracker.GetScore()} pts";
            if (deathText != null)
                deathText.text = $"Deaths: {tracker.GetDeathCount()}";
        }
    }
    void Update()
    {
     if (tracker != null)
        {
            if (scoreText != null)
                scoreText.text = $"Score: {tracker.GetScore()} pts";
            if (deathText != null)
                deathText.text = $"Deaths: {tracker.GetDeathCount()}";
        }   
    }
}
