using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRSimpleInteractable))]
public class Lever : MonoBehaviour
{
    private const float LIMIT_ERROR_SQR_VALUE = 0.0001f; // 오차 보정 상수
    private const float TRIGGER_ON_DISTANCE_RATIO = 0.9f; // 레버를 90% 내리면 활성화
    private const float TRIGGER_OFF_DISTANCE_RATIO = 0.1f; // 레버가 10% 이내면 비활성화
    private const float TRIGGER_SET_JUDGE_RATIO = 0.5f; // 레버의 중심을 기준으로 트리거 판단
    
    [SerializeField] private Vector3 _localLeverRotAxis = Vector3.right; // 레버 회전축
    [SerializeField] private Vector3 _localLeverRefDirection = Vector3.up; // 레버의 0도 기준 방향
    [SerializeField] private float _triggerOffAngle = -90f;
    [SerializeField] private float _triggerOnAngle = 90f;
    [SerializeField] private float _returnSpeed = 180f; // 놓았을 때 돌아가는 속도
    [SerializeField] private bool _isOn = false; // 활성화 여부.

    public event Action<bool> OnLeverTriggered;
    public bool IsOn => _isOn;
    
    private Rigidbody _leverRb;
    private XRSimpleInteractable _handleGrab;
    private Transform _handPosition; // 손(컨트롤러)의 위치
    private Quaternion _offLeverLocalRotation; // 초기 레버 회전값(비활성화 상태)
    private float _currentRotValue; // 현재 회전값
    private float _restRotValue; // 레버 놓을 때 최근 회전값 갱신 용도
    private float _grabRotDistance; // 손과 레버 간의 각도 차이
    private Transform _leverParent;
    private bool _isCalculated; // 잡았을 때 차이 계산 여부 판별 용도
    
    private void Awake() => Initialize();

    private void OnEnable() => BindEvents();

    private void FixedUpdate()
    {
        if (_handPosition != null)
        {
            MoveLever();
        }
        else
        {
            EaseLever();
        }
    }
    
    private void OnDisable()
    {
        UnbindEvents();
        _handPosition = null;
    }

    private void BindEvents()
    {
        _handleGrab.selectEntered.AddListener(GrabHandle);
        _handleGrab.selectExited.AddListener(ReleaseHandle);
    }

    private void UnbindEvents()
    {
        _handleGrab.selectEntered.RemoveListener(GrabHandle);
        _handleGrab.selectExited.RemoveListener(ReleaseHandle);
    }

    private void GrabHandle(SelectEnterEventArgs args)
    {
        _handPosition = args.interactorObject.GetAttachTransform(_handleGrab);
        _isCalculated = false; // 계산은 FixedUpdate에서 진행 예정
    }

    private void ReleaseHandle(SelectExitEventArgs args)
    {
        _handPosition = null;
        
        if (GetLeverAngleRatio() >= TRIGGER_SET_JUDGE_RATIO)
        {
            _restRotValue = _triggerOnAngle;
        }
        else
        {
            _restRotValue = _triggerOffAngle;
        }
    }

    private float GetHandRotationToLever()
    {
        Vector3 axis = _leverParent.TransformDirection(_offLeverLocalRotation *
                                                       _localLeverRotAxis); // 회전축
        Vector3 zeroDirection = _leverParent.
                                TransformDirection(_offLeverLocalRotation * 
                                                   _localLeverRefDirection); // 0도 방향
        Vector3 toHand = Vector3.ProjectOnPlane(_handPosition.position - 
                                                transform.position, axis); // 손 방향

        return Vector3.SignedAngle(zeroDirection, toHand, axis);
    }

    private void MoveLever()
    {
        float handAngle = GetHandRotationToLever();
        
        if (!_isCalculated)
        {
            _grabRotDistance = handAngle - _currentRotValue;
            _isCalculated = true;
            return;
        }
        
        float targetAngle = Mathf.DeltaAngle(0f, handAngle - _grabRotDistance);
        _currentRotValue = Mathf.Clamp(targetAngle, _triggerOffAngle, _triggerOnAngle);

        _leverRb.MoveRotation(_offLeverLocalRotation * Quaternion.AngleAxis(_currentRotValue, _localLeverRotAxis));
    }

    private void EaseLever()
    {
        if (Mathf.Approximately(_currentRotValue, _restRotValue))
        {
            return;
        }
        
        _currentRotValue = Mathf.MoveTowards(_currentRotValue, _restRotValue,
                                            _returnSpeed * Time.deltaTime);
    }
    
    private float GetLeverAngleRatio()
    {
        // 레버 각도에 따른 비율값을 반환, 레버에서 손 뗐을 때 어디로 위치할지 비교
        return Mathf.InverseLerp(_triggerOffAngle, _triggerOnAngle, _currentRotValue);
    }
    
    private void Initialize()
    {
        _leverParent = transform.parent;
        
        _leverRb = GetComponent<Rigidbody>();
        _handleGrab = GetComponent<XRSimpleInteractable>();

        // 레버 초기 배치 상태 저장 구간
        _offLeverLocalRotation = transform.localRotation;
        _localLeverRotAxis = _localLeverRotAxis.normalized;
        
        // 물리 영향 없이 움직이도록 설정
        _leverRb.isKinematic = true;
        _leverRb.interpolation = RigidbodyInterpolation.Interpolate;
        
        // 초기 회전값 세팅
        _currentRotValue = _isOn ? _triggerOnAngle : _triggerOffAngle;
        _restRotValue = _currentRotValue;
        transform.localRotation = _offLeverLocalRotation * 
                                  Quaternion.AngleAxis(_currentRotValue, _localLeverRotAxis);
    }
}