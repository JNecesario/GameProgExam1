using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeDeathController : MonoBehaviour
{
    // Event for respawn so other scripts can subscribe
    public event System.Action OnPlayerRespawn;

    [Header("Player Reference")]
    public GameObject player;

    [Header("Life System")]
    public int deathCount;
    public int coins;

    [Header("Spawn Points")]
    public Transform[] spawnPoints = new Transform[3];
    private int currentSpawnIndex = 0;
    private ScoreTracker scoreTracker;
    void Start()
    {
        RespawnPlayer();
        scoreTracker = FindObjectOfType<ScoreTracker>();
    }

    // Call this to switch to a different spawn point (0, 1, or 2)
    public void SetSpawnPoint(int index)
    {
        if (index >= 0 && index < spawnPoints.Length)
        {
            currentSpawnIndex = index;
        }
    }

    // Call this when the player dies
    public void PlayerDied()
    {
        deathCount++;
        if (scoreTracker != null)
        {
            scoreTracker.deathCount ++;
        }
        RespawnPlayer();
    }

    // Respawn player at the current spawn point
    private void RespawnPlayer()
    {
        if (player != null && spawnPoints[currentSpawnIndex] != null)
        {
            player.transform.position = spawnPoints[currentSpawnIndex].position;
            player.transform.rotation = spawnPoints[currentSpawnIndex].rotation;
            player.SetActive(true);
            // Notify listeners that the player has respawned
            OnPlayerRespawn?.Invoke();
        }
    }
}
