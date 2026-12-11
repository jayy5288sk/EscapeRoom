using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
public class ReturnItem : MonoBehaviour
{
    private Vector3 _startPosition; // 초기 물건 위치
    private Quaternion _startRotation; // 초기 물건 회전값
    private Rigidbody _itemRb;
    private XRGrabInteractable _grabInteract;

    private void Awake()
    {
        InitializeValues();
    }

    /// <summary>
    /// 물건을 제자리로 돌려놓는 함수
    /// </summary>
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
