using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
public class ReturnItem : MonoBehaviour
{
    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private Rigidbody _itemRb;
    private XRGrabInteractable _grabInteract;

    private void Awake()
    {
        InitializeValues();
    }

    public void InPlace()
    {
        if (_grabInteract != null && _grabInteract.isSelected)
        {
            return;
        }
        
        _itemRb.linearVelocity = Vector3.zero;
        _itemRb.angularVelocity = Vector3.zero;
        
        _itemRb.position = _startPosition;
        _itemRb.rotation = _startRotation;
    }
    
    private void InitializeValues()
    {
        _itemRb = GetComponent<Rigidbody>();
        _grabInteract = GetComponent<XRGrabInteractable>();
        
        _startPosition = transform.position;
        _startRotation = transform.rotation;
    }
}
