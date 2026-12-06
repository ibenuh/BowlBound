using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using PrimeTween;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject levelCompletePanel;

    [Header("Close Animation")]
    [SerializeField] private float closeDuration = 0.18f;
    [SerializeField] private Ease closeEase = Ease.InBack;

    [Header("Scene Navigation")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Audio Toggle (Optional Sprite Swap)")]
    [SerializeField] private Image soundButtonIcon;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private bool isPaused;
    private bool isAnimating;
    private CanvasGroup pauseCanvasGroup;
    private const string MUTE_KEY = "IsMuted";

    private void Start()
    {
        if (pausePanel != null)
        {
            pauseCanvasGroup = pausePanel.GetComponent<CanvasGroup>();
            pausePanel.SetActive(false);
        }

        ApplySavedAudioState();
    }

    private void Update()
    {
        if (isAnimating) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (levelCompletePanel != null && levelCompletePanel.activeSelf)
                return;

            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (isAnimating) return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!isPaused || isAnimating) return;

        if (pausePanel == null)
        {
            isPaused = false;
            Time.timeScale = 1f;
            return;
        }

        isAnimating = true;

        Tween.StopAll(pausePanel.transform);
        if (pauseCanvasGroup != null)
        {
            Tween.StopAll(pauseCanvasGroup);
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
            Tween.Alpha(pauseCanvasGroup, endValue: 0f, duration: closeDuration, useUnscaledTime: true);
        }

        Tween.Scale(pausePanel.transform, endValue: Vector3.one * 0.8f, duration: closeDuration, ease: closeEase, useUnscaledTime: true)
            .OnComplete(() =>
            {
                pausePanel.SetActive(false);

                if (pauseCanvasGroup != null)
                {
                    pauseCanvasGroup.interactable = true;
                    pauseCanvasGroup.blocksRaycasts = true;
                }

                isPaused = false;
                isAnimating = false;
                Time.timeScale = 1f;
            });
    }

    public void ToggleSound()
    {
        bool isMuted = PlayerPrefs.GetInt(MUTE_KEY, 0) == 1;
        isMuted = !isMuted;

        PlayerPrefs.SetInt(MUTE_KEY, isMuted ? 1 : 0);
        PlayerPrefs.Save();

        ApplySavedAudioState();
    }

    private void ApplySavedAudioState()
    {
        bool isMuted = PlayerPrefs.GetInt(MUTE_KEY, 0) == 1;
        AudioListener.volume = isMuted ? 0f : 1f;

        if (soundButtonIcon != null && soundOnSprite != null && soundOffSprite != null)
            soundButtonIcon.sprite = isMuted ? soundOffSprite : soundOnSprite;
    }

    public void GoToMainMenu()
    {
        isPaused = false;
        isAnimating = false;

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(mainMenuSceneName);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void RetryLevel()
    {
        isPaused = false;
        isAnimating = false;
        string currentScene = SceneManager.GetActiveScene().name;

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(currentScene);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(currentScene);
        }
    }
}