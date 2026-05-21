using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class LockOpen : MonoBehaviour
{
    public XRSocketInteractor socket;

    public GameObject GetSocketedObject()
    {
        if (socket.interactablesSelected.Count > 0)
        {
            return socket.interactablesSelected[0].transform.gameObject;
        }

        return null;
    }

    public void OpenLock()
    {
        GameObject socketedObject = GetSocketedObject();

        Destroy(socketedObject);
        Destroy(gameObject);
    }

}
