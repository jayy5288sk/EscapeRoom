using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRSimpleInteractable))]
public class Lever : MonoBehaviour
{
    private const float TRIGGER_ON_ANGLE_RATIO = 0.9f; // 레버를 90% 내리면 활성화
    private const float TRIGGER_OFF_ANGLE_RATIO = 0.1f; // 레버가 10% 이내면 비활성화
    private const float TRIGGER_SET_JUDGE_RATIO = 0.5f; // 레버의 중심을 기준으로 트리거 판단

    [SerializeField] private Vector3 _localLeverRotAxis = Vector3.right; // 레버 회전축
    [SerializeField] private Vector3 _localLeverRefDirection = Vector3.up; // 레버의 0도 기준 방향
    [SerializeField] private float _triggerOffAngle = 20f; // 꺼짐 상태 각도
    [SerializeField] private float _triggerOnAngle = 160f; // 켜짐 상태 각도
    [SerializeField] private float _lockedWiggleAngle = 5f; // 잠겼을 때 덜컹거릴 각도
    [SerializeField] private float _returnSpeed = 180f; // 놓았을 때 돌아가는 속도
    [SerializeField] private bool _isLocked = true; // 현재 잠긴 레버인지 여부
    [SerializeField] private bool _isOn = false; // 활성화 여부

    public event Action<bool> OnLeverTriggered;
    public bool IsOn => _isOn;
    public bool IsLocked => _isLocked;

    private Rigidbody _leverRb;
    private XRSimpleInteractable _handleGrab;
    private Transform _handPosition; // 손(컨트롤러)의 위치
    private Quaternion _baseLeverLocalRotation; // 배치 당시 레버 회전값(0도 기준)
    private float _currentRotValue; // 현재 회전값
    private float _restRotValue; // 레버 놓을 때 돌아갈 회전값
    private float _grabRotDistance; // 손과 레버 간의 각도 차이
    private Transform _leverParent;
    private bool _isCalculated; // 잡았을 때 차이 계산 여부 판별 용도
    private bool _isAtLockLimit; // 잠금 한계 여부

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
        _isAtLockLimit = false;

        // 중간을 넘겼으면 켜짐 쪽, 아니면 꺼짐 쪽으로 돌아감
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
        Vector3 axis = _leverParent.TransformDirection(_baseLeverLocalRotation *
                                                       _localLeverRotAxis); // 회전축
        Vector3 zeroDirection = _leverParent.TransformDirection(_baseLeverLocalRotation *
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
        _currentRotValue = ClampLeverAngle(targetAngle);

        ApplyLeverRotation();
        CheckLeverTriggered();
        CheckLockedLimit();
    }

    private void EaseLever()
    {
        if (Mathf.Approximately(_currentRotValue, _restRotValue))
        {
            return;
        }

        _currentRotValue = Mathf.MoveTowards(_currentRotValue, _restRotValue,
                                            _returnSpeed * Time.fixedDeltaTime);
        ApplyLeverRotation();
        CheckLeverTriggered();
    }

    // 움직일 수 있는 범위로 각도 제한
    private float ClampLeverAngle(float angle)
    {
        float limitAngle = _triggerOnAngle;

        // 잠겼으면 꺼짐 위치에서 덜컹거릴 정도만
        if (_isLocked)
        {
            limitAngle = _triggerOffAngle + Mathf.Sign(_triggerOnAngle - _triggerOffAngle) *
                                            _lockedWiggleAngle;
        }

        float minAngle = Mathf.Min(_triggerOffAngle, limitAngle);
        float maxAngle = Mathf.Max(_triggerOffAngle, limitAngle);

        if (angle >= minAngle && angle <= maxAngle)
        {
            return angle;
        }

        // 범위를 벗어나면 가까운 쪽 끝에 고정 (손이 반대편으로 넘어가도 반대쪽 끝으로 튀지 않도록)
        float distanceToMin = Mathf.Abs(Mathf.DeltaAngle(angle, minAngle));
        float distanceToMax = Mathf.Abs(Mathf.DeltaAngle(angle, maxAngle));

        return distanceToMin <= distanceToMax ? minAngle : maxAngle;
    }

    private void ApplyLeverRotation()
    {
        Quaternion localRot = _baseLeverLocalRotation *
                              Quaternion.AngleAxis(_currentRotValue, _localLeverRotAxis);

        // MoveRotation은 월드 회전값을 받으므로 부모 회전을 곱해서 전달
        _leverRb.MoveRotation(_leverParent.rotation * localRot);
    }

    private void CheckLeverTriggered()
    {
        float ratio = GetLeverAngleRatio();

        if (!_isOn && ratio >= TRIGGER_ON_ANGLE_RATIO)
        {
            _isOn = true;
            OnLeverTriggered?.Invoke(true);
        }
        else if (_isOn && ratio <= TRIGGER_OFF_ANGLE_RATIO)
        {
            _isOn = false;
            OnLeverTriggered?.Invoke(false);
        }
    }

    private void CheckLockedLimit()
    {
        // 잠기지 않았다면 굳이 할 필요 없음
        if (!_isLocked)
        {
            return;
        }

        // 덜컹거릴 수 있는 끝에 닿았는가
        bool isAtLimit = Mathf.Abs(Mathf.DeltaAngle(_currentRotValue, _triggerOffAngle)) >=
                         _lockedWiggleAngle - 0.1f;

        if (isAtLimit && !_isAtLockLimit)
        {
            Debug.Log("레버 덜컹");
        }

        _isAtLockLimit = isAtLimit;
    }

    private float GetLeverAngleRatio()
    {
        // 레버 각도에 따른 비율값을 반환, 레버에서 손 뗐을 때 어디로 위치할지 비교
        return Mathf.InverseLerp(_triggerOffAngle, _triggerOnAngle, _currentRotValue);
    }

    public void UnlockLever()
    {
        // 이미 풀려있으면
        if (!_isLocked)
        {
            return;
        }

        _isLocked = false;
        _isAtLockLimit = false;
    }

    private void Initialize()
    {
        _leverParent = transform.parent;

        _leverRb = GetComponent<Rigidbody>();
        _handleGrab = GetComponent<XRSimpleInteractable>();

        // 레버 초기 배치 상태 저장 구간
        _baseLeverLocalRotation = transform.localRotation;
        _localLeverRotAxis = _localLeverRotAxis.normalized;

        // 물리 영향 없이 움직이도록 설정
        _leverRb.isKinematic = true;
        _leverRb.interpolation = RigidbodyInterpolation.Interpolate;

        // 초기 회전값 세팅
        _currentRotValue = _isOn ? _triggerOnAngle : _triggerOffAngle;
        _restRotValue = _currentRotValue;
        transform.localRotation = _baseLeverLocalRotation *
                                  Quaternion.AngleAxis(_currentRotValue, _localLeverRotAxis);
    }
}
