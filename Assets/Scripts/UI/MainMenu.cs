using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _mainRoot;
    [SerializeField] private Button _gameStartButton;
    [SerializeField] private Button _exitButton;
    [SerializeField] private GameObject[] _disableLocomotion;

    private void Awake() => Init();

    private void OnEnable() => BindEvents();

    private void OnDisable()=> UnbindEvents();

    private void BindEvents()
    {
        _gameStartButton.onClick.AddListener(StartGame);
        _exitButton.onClick.AddListener(ExitGame);
    }

    private void UnbindEvents()
    {
        _gameStartButton.onClick.RemoveListener(StartGame);
        _exitButton.onClick.RemoveListener(ExitGame);
    }

    private void StartGame()
    {
        _mainRoot.SetActive(false);

        foreach (GameObject obj in _disableLocomotion)
        {
            obj.SetActive(true);
        }
    }

    private void ExitGame()
    {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
    
    private void Init()
    {
        _mainRoot.SetActive(true);

        foreach (GameObject obj in _disableLocomotion)
        {
            obj.SetActive(false);
        }
    }
}
