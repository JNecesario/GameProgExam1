using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disappearing : MonoBehaviour
{
    private LifeDeathController lifeDeathController;
    private MeshRenderer meshRenderer;
    private Collider blockingCollider;
    private Collider triggerCollider;

    void OnEnable()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        // Find colliders: one trigger, one not
        Collider[] colliders = GetComponents<Collider>();
        foreach (var c in colliders)
        {
            if (c.isTrigger)
                triggerCollider = c;
            else
                blockingCollider = c;
        }
        // Always try to find the current scene's LifeDeathController
        lifeDeathController = FindObjectOfType<LifeDeathController>();
        if (lifeDeathController != null)
        {
            lifeDeathController.OnPlayerRespawn += Reactivate;
        }
    }

    void OnDisable()
    {
        if (lifeDeathController != null)
        {
            lifeDeathController.OnPlayerRespawn -= Reactivate;
        }
    }

    public float disappearDelay = 0.5f;

    private void OnTriggerEnter(Collider other)
    {   
    Debug.Log("Trigger entered by: " + other.name);
        if (other.CompareTag("Player"))
        {
            StartCoroutine(DisappearAfterDelay());
        }
    }

    private IEnumerator DisappearAfterDelay()
    {
    yield return new WaitForSeconds(disappearDelay);
    if (meshRenderer != null) meshRenderer.enabled = false;
    if (blockingCollider != null) blockingCollider.enabled = false;
    // Do NOT disable the trigger collider
    }

    // This method will be called when the player respawns
    private void Reactivate()
    {
    if (meshRenderer != null) meshRenderer.enabled = true;
    if (blockingCollider != null) blockingCollider.enabled = true;
    }

    // OnDestroy not needed, handled by OnDisable
}
