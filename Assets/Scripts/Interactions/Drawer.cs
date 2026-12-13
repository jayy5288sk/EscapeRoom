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
    private XRGrabInteractable _knobGrab;
    private Transform _handPosition; // 손(컨트롤러)의 위치
    private Vector3 _closedDrawerLocalPosition; // 수납장 닫혔을 때 위치
    private float _openedDistance; // 열린 거리
    private float _grabDistance; // 손의 위치와 열린만큼의 거리
    private bool _isSendOpened; // 이벤트 전달 여부
    private bool _isAtLockLimit; // 잠금 한계 여부
    private Transform _drawerParent;

    private void Awake() => Initialize();

    private void OnEnable() => BindEvents();
    
    private void FixedUpdate()
    {
        if (_handPosition == null)
        {
            return;
        }
        
        MoveDrawer();
    }

    private void OnDisable()
    {
        UnbindEvents();
        _handPosition = null;
    }

    private void BindEvents()
    {
        _knobGrab.selectEntered.AddListener(GrabHandle);
        _knobGrab.selectExited.AddListener(ReleaseHandle);
    }

    private void UnbindEvents()
    {
        _knobGrab.selectEntered.RemoveListener(GrabHandle);
        _knobGrab.selectExited.RemoveListener(ReleaseHandle);
    }
    
    private void GrabHandle(SelectEnterEventArgs args)
    {
        _handPosition = args.interactorObject.GetAttachTransform(_knobGrab);
        _grabDistance = GetHandDepthToDrawer() - _openedDistance;
    }

    private void ReleaseHandle(SelectExitEventArgs args)
    {
        _handPosition = null;
        _isAtLockLimit = false;
    }

    private float GetHandDepthToDrawer()
    {
        Vector3 pullDirection = _drawerParent.forward; // z축 방향
        float distance = Vector3.Dot(pullDirection, (_handPosition.position -
                                                            GetClosedDrawerPosition())); 
        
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
        _drawerRb.MovePosition(GetClosedDrawerPosition() + 
                               (_drawerParent.forward * _openedDistance));
        
        CheckDrawerOpened();
        CheckLockedLimit();
    }

    // 닫힌 서랍 위치
    private Vector3 GetClosedDrawerPosition()
    {
        return _drawerParent.parent.TransformPoint(_closedDrawerLocalPosition);
    }

    private void CheckDrawerOpened()
    {
        // 열렸다고 보냈거나 잠겨있을 경우
        if (_isSendOpened || _isLocked)
        {
            return;
        }

        // 열릴 만큼의 길이일 경우, 열렸다고 판정 후 이벤트 전파
        if (_openedDistance >= _maxDrawerOpenDistance * ESTIMATE_DRAWER_OPENED_RATIO)
        {
            _isSendOpened = true;
            OnDrawerOpened?.Invoke();
        }
    }

    private void CheckLockedLimit()
    {
        // 잠기지 않았다면 굳이 할 필요 없음
        if (!_isLocked)
        {
            return;
        }

        // 끝에 닿았는가
        bool isAtLimit = _openedDistance >= _drawerWiggleDistance - LIMIT_MAX_PULL_ERROR_VALUE;

        if (isAtLimit && !_isAtLockLimit)
        {
            Debug.Log("덜컹");
        }
        
        _isAtLockLimit = isAtLimit;
    }

    public void UnlockDrawer()
    {
        // 이미 열려있으면
        if (!_isLocked)
        {
            return;
        }

        _isLocked = false;
        _isAtLockLimit = false;
    }
    
    private void Initialize()
    {
        _drawerParent = transform.parent;
        
        _drawerRb = GetComponent<Rigidbody>();
        _knobGrab = GetComponent<XRGrabInteractable>();

        // 서랍 초기 위치값(잠김 상태)
        _closedDrawerLocalPosition = transform.localPosition;
        
        // 물리 영향 없이 움직이도록 설정
        _drawerRb.isKinematic = true;
        _drawerRb.interpolation = RigidbodyInterpolation.Interpolate;
        
        // 잡을 때, 손을 따라가지 않도록 방지
        _knobGrab.trackPosition = false;
        _knobGrab.trackRotation = false;
        _knobGrab.throwOnDetach = false;
        _knobGrab.movementType = XRBaseInteractable.MovementType.Kinematic;
    }
}
