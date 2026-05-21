using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SwitchAnimation : MonoBehaviour
{
    private Animator animator;
    public TextMeshProUGUI text;
    private bool isSwitchOn = false;
    [SerializeField] private BoxCollider[] LeverColliders;
    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    public void SwitchAnim()
    {
        animator.SetBool("SwitchOn", !animator.GetBool("SwitchOn"));
        isSwitchOn = !isSwitchOn;
    }

    public void LeverAnim()
    {
        animator.SetBool("LeverOn", !animator.GetBool("LeverOn"));
    }
    
    public void ChangeText()
    {
        if (isSwitchOn)
        {
            text.text = "Levers Activated";
        }
        else
        {
            text.text = "Levers Deactivated";
        }
    }

    public void ToggleColliders()
    {
        foreach (BoxCollider collider in LeverColliders)
        {
            collider.enabled = isSwitchOn;
        }
    }
}
