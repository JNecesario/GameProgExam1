
using UnityEngine;

public class SpawnPointTrigger : MonoBehaviour
{
    public int spawnIndex;
    public LifeDeathController lifeDeathController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && lifeDeathController != null)
        {
            lifeDeathController.SetSpawnPoint(spawnIndex);
        }
    }
}
