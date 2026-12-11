using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class Drawer : MonoBehaviour
{
    private const float LIMIT_MAX_PULL_ERROR_VALUE = 0.001f; // 끝까지 당겼을 때 오차 보정 상수
    private const float ESTIMATE_DRAWER_OPENED_RATIO = 0.5f; // 최대 거리에서 얼만큼 열려야 열림 판정을 할 지 비율 상수

    [SerializeField] private float _maxDrawerOpenDistance = 0.4f; // 수납장 열 수 있는 거리
    [SerializeField] private float _drawerWiggleDistance = 0.015f; // 덜컹거릴 때 거리
    [SerializeField] private bool _isLocked = true; // 현재 잠긴 수납장인지 여부
    
    public event Action OnDrawerOpened;
    
    private Rigidbody _drawerRb;
    private XRGrabInteractable _knobGrap;
    private Transform _handPosition; // 손(컨트롤러)의 위치
    private Vector3 _closedPosition; // 수납장 닫혔을 때 위치
    private float _openedDistance; // 열린 거리
    private float _grabDistance; // 손의 위치와 열린만큼의 거리
    private bool _isSendOpened; // 이벤트 전달 여부
    private bool _isAtLockLimit; // 잠금 한계 여부

    private void Awake() => Initialize();

    private void GrabHandle(SelectEnterEventArgs args)
    {
        _handPosition = args.interactorObject.GetAttachTransform(_knobGrap);
        _grabDistance = GetHandDepthToDrawer() - _openedDistance;
    }

    private void ReleaseHandle(SelectEnterEventArgs args)
    {
        _handPosition = null;
    }

    private float GetHandDepthToDrawer()
    {
        Vector3 pullDirection = transform.parent.forward; // z축 방향
        float distance = Vector3.Dot(pullDirection, (_handPosition.position - _closedPosition)); 
        
        return distance;
    }

    private void MoveDrawer()
    {
        float maxDrawDistance;
        
        // 잠겼으면 덜컹거릴 정도의 거리, 열렸다면 열 수 있는 가용 거리만큼
        if (_isLocked) 
        {
            maxDrawDistance = _drawerWiggleDistance;
        }
        else
        {
            maxDrawDistance = _maxDrawerOpenDistance;
        }
        
        // 열 수 있는 거리 제한 
        _openedDistance = Mathf.Clamp((GetHandDepthToDrawer() - _grabDistance), 0, maxDrawDistance); 
        
        // 서랍의 실질적인 이동
        _drawerRb.MovePosition(_closedPosition + (transform.parent.forward * _openedDistance));
    }
    
    private void Initialize()
    {
        _drawerRb = GetComponent<Rigidbody>();
        _knobGrap = GetComponent<XRGrabInteractable>();

        // 서랍 초기 위치값(잠김 상태)
        _closedPosition = transform.position;
        
        // 잡을 때, 손을 따라가지 않도록 방지
        _knobGrap.trackPosition = false;
        _knobGrap.trackRotation = false;
        _knobGrap.throwOnDetach = false;
    }
}
