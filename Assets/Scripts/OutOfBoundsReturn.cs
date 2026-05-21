using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutOfBoundsReturn : MonoBehaviour
{
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    private void Update() {
        if (transform.position.y < -10f) 
        {
            ReturnToStart();
        }
    }

    public void ReturnToStart()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
