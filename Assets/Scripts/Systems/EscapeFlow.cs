using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class EscapeFlow : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor[] _fuseSockets;

    [SerializeField] private Lever _lever;

    [SerializeField] private XRSimpleInteractable _exitButton;

    [SerializeField] private GameObject _poweredLighting; // 클리어 시 켜질 조명 (Lighting_Powered)
    [SerializeField] private GameObject _blackoutLighting; // 클리어 시 꺼질 조명 (Lighting_Blackout), 비워두면 유지

    public event Action OnEscaped;

    private bool _isLeverUnlocked; // 레버 잠금 해제 여부
    private bool _isPowered; // 레버를 내려 전원이 들어왔는지 여부
    private bool _isEscaped; // 클리어 여부

    private void Awake() => Initialize();

    private void OnEnable() => BindEvents();

    private void OnDisable() => UnbindEvents();

    private void BindEvents()
    {
        foreach (XRSocketInteractor socket in _fuseSockets)
        {
            socket.selectEntered.AddListener(InsertFuse);
        }

        _lever.OnLeverTriggered += TriggerLever;
        _exitButton.selectEntered.AddListener(PressExitButton);
    }

    private void UnbindEvents()
    {
        foreach (XRSocketInteractor socket in _fuseSockets)
        {
            socket.selectEntered.RemoveListener(InsertFuse);
        }

        _lever.OnLeverTriggered -= TriggerLever;
        _exitButton.selectEntered.RemoveListener(PressExitButton);
    }

    private void InsertFuse(SelectEnterEventArgs args)
    {
        // 이미 레버가 풀렸다면
        if (_isLeverUnlocked)
        {
            return;
        }

        // 모든 슬롯에 퓨즈가 꽂혔는지 확인
        foreach (XRSocketInteractor socket in _fuseSockets)
        {
            if (!socket.hasSelection)
            {
                return;
            }
        }

        _isLeverUnlocked = true;
        _lever.UnlockLever();
        Debug.Log("퓨즈 장착 완료, 레버 잠금 해제");
    }

    private void TriggerLever(bool isOn)
    {
        // 클리어 이후엔 레버를 올려도 상관 없음
        if (_isEscaped)
        {
            return;
        }

        _isPowered = isOn;
        _exitButton.enabled = isOn;
    }

    private void PressExitButton(SelectEnterEventArgs args)
    {
        if (!_isPowered || _isEscaped)
        {
            return;
        }

        _isEscaped = true;

        _poweredLighting.SetActive(true);

        if (_blackoutLighting != null)
        {
            _blackoutLighting.SetActive(false);
        }

        Debug.Log("탈출 성공");
        OnEscaped?.Invoke();
    }

    private void Initialize()
    {
        // 시작 상태: 전원 꺼짐, 버튼 비활성화
        _poweredLighting.SetActive(false);
        _exitButton.enabled = false;

        // 퓨즈 슬롯이 연결되지 않으면 레버가 절대 풀리지 않으므로 경고
        if (_fuseSockets == null || _fuseSockets.Length == 0)
        {
            Debug.LogWarning("EscapeFlow: Fuse Sockets가 비어 있어 레버가 잠금 해제되지 않음", this);
        }
    }
}
