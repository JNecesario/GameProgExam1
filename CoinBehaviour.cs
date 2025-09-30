using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinBehaviour : MonoBehaviour
{
    private ScoreTracker tracker;

    void Start()
    {
        tracker = FindObjectOfType<ScoreTracker>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (tracker != null)
            {
                tracker.AddScore(1);
            }
            Destroy(gameObject);
        }
    }
}
