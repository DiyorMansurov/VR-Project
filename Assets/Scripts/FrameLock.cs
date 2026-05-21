using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.Events;

public class FrameLock : MonoBehaviour
{
    [SerializeField] int[] _lockCode = new int[3] { 1, 2, 3 };
    int[] _enteredCode = { 0, 0, 0 };

    private XRSocketInteractor[] _interactors;
    [SerializeField] UnityEvent _onCheck;

    private void Start()
    {
        _interactors = GetComponentsInChildren<XRSocketInteractor>();
    }

     public void EnterSocket(int socketIndex)
    {
        Debug.Log("called");

        if (socketIndex >= _interactors.Length)
            return;
        Debug.Log("Socket index valid");

        var interactables = _interactors[socketIndex].interactablesSelected;

        if (interactables.Count == 0)
            return;
        Debug.Log("Interactables not empty");

        FrameID id = interactables[0].transform.GetComponent<FrameID>();

        

        if (id == null)
            return;
        Debug.Log("Id not null");
        _enteredCode[socketIndex] = id.GetID();

        if (CheckCode())
            _onCheck.Invoke();
        
        Debug.Log("Entered code: " + _enteredCode[0] + ", " + _enteredCode[1] + ", " + _enteredCode[2]);
    }

    private bool CheckCode()
    {
        if (_enteredCode.Length == _lockCode.Length)
        {
            for(int i = 0;  i < _enteredCode.Length; i++)
            {
                if (_enteredCode[i] != _lockCode[i])
                    return false;
            }
            return true;
        }
        else return false;
    }
}
