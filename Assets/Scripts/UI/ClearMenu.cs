using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClearMenu : MonoBehaviour
{
    [SerializeField] private EscapeFlow _escapeFlow; // 완료 받아올 곳
    [SerializeField] private GameObject _clearRoot;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _exitButton;
    [SerializeField] private float _showDelay = 2f; // 완료 시 UI 발생 딜레이
    [SerializeField] private GameObject[] _disableLocomotion;
    
    private Coroutine _uiPopupCoroutine;
    
    private void Awake() => Init();

    private void OnEnable() => BindEvents();

    private void OnDisable() => UnbindEvents();

    private void BindEvents()
    {
        _escapeFlow.OnEscaped += ShowClearMenu;
        _restartButton.onClick.AddListener(RestartGame);
        _exitButton.onClick.AddListener(ExitGame);
    }

    private void UnbindEvents()
    {
        _escapeFlow.OnEscaped -= ShowClearMenu;
        _restartButton.onClick.RemoveListener(RestartGame);
        _exitButton.onClick.RemoveListener(ExitGame);
    }

    private void ShowClearMenu()
    {
        if (_uiPopupCoroutine != null)
        {
            return;
        }

        _uiPopupCoroutine = StartCoroutine(UIPopupCoroutine());
    }

    private IEnumerator UIPopupCoroutine()
    {
        yield return new WaitForSeconds(_showDelay);
        
        _clearRoot.SetActive(true);

        foreach (GameObject obj in _disableLocomotion)
        {
            obj.SetActive(false);
        }
    }

    private void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    private void ExitGame()
    {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }

    private void Init()
    {
        _clearRoot.SetActive(false);
    }
}
