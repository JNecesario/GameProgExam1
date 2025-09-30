using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreTracker : MonoBehaviour
{
    public static ScoreTracker Instance { get; private set; }

    private LifeDeathController lifeDeathController;
    public int deathCount = 0;
    public int score = 0;

    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
    }

    void Update()
    {
       
    }


    public int GetScore()
    {
        return score;
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    public int GetDeathCount()
    {
        return deathCount;
    }
    public void Reset()
    {
        deathCount = 0;
        score = 0;
        
    }
}