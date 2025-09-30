using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartButtonBehaviour : MonoBehaviour
{
    public void OnStartButtonPressed()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1); // Load the first game scene
    }
}
