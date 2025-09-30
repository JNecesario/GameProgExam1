using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogRoll : MonoBehaviour
{
    public float rollSpeed = 90f; // degrees per second

    void Update()
    {
        // Roll around the local X axis (adjust axis if needed)
        transform.Rotate(Vector3.right, rollSpeed * Time.deltaTime, Space.Self);
    }
}
