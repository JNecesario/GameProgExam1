using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBehaviour : MonoBehaviour
{
    public LifeDeathController lifeDeathController;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("IsHazard"))
        {
            if (lifeDeathController != null)
            {
                lifeDeathController.PlayerDied();
            }
        }
    }
}
