using UnityEngine;

public class CanvasPivot : MonoBehaviour
{
    [SerializeField] private Transform targetCamera;
    [SerializeField] private Vector3 offset = new Vector3(0, 1.5f, 0);

    private Transform parentObject;

    private void Start()
    {
        parentObject = transform.parent;

        if (targetCamera == null)
            targetCamera = Camera.main.transform;
    }

    private void LateUpdate()
    {
        // Keep above object
        transform.position = parentObject.position + offset;

        // Look at player
        transform.forward = transform.position - targetCamera.position;
    }
}