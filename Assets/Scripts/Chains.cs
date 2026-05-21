using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chains : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private Animator animator;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Mop"))
        {
            if (transform.childCount > 0)
                return;

            rb.isKinematic = false;
            animator.SetTrigger("OpenDoor");
            winScreen.SetActive(true);
        }
    }

}
