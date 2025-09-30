using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EndSceneScors : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text deathText;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        ScoreTracker tracker = FindObjectOfType<ScoreTracker>();
        if (tracker != null)
        {
            if (scoreText != null)
                scoreText.text = $"Score: {tracker.GetScore()} pts";
            if (deathText != null)
                deathText.text = $"Deaths: {tracker.GetDeathCount()}";
                
            tracker.Reset(); // Reset scores for next game
        }
    }
}
