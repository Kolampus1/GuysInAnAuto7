using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string _gameSceneName = "1. Game";
    [SerializeField] private AudioClip _buttonClickClip;

    private AudioSource _audioSource;
    private bool _isHandlingClick;

    private void Awake()
    {
        TryGetComponent(out _audioSource);

        if (_audioSource != null)
            _audioSource.playOnAwake = false;
    }

    public void StartNewGame()
    {
        StartCoroutine(HandleClickThen(LoadGameScene));
    }

    public void QuitGame()
    {
        StartCoroutine(HandleClickThen(QuitApplication));
    }

    private IEnumerator HandleClickThen(Action action)
    {
        if (_isHandlingClick)
            yield break;

        _isHandlingClick = true;

        yield return PlayButtonClick();

        action?.Invoke();
    }

    private IEnumerator PlayButtonClick()
    {
        if (_audioSource == null)
            yield break;

        _audioSource.clip = _buttonClickClip;
        _audioSource.Play();
        yield return new WaitWhile(() => _audioSource.isPlaying);
    }

    private void LoadGameScene()
    {
        SceneManager.LoadScene(_gameSceneName);
    }

    private void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}