using UnityEngine;
using UnityEngine.UI;
using PrimeTween;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditPanel;

    [Header("Close Animation")]
    [SerializeField] private float closeDuration = 0.18f;
    [SerializeField] private Ease closeEase = Ease.InBack;

    [Header("Audio Toggle (Optional Sprite Swap)")]
    [SerializeField] private Image soundButtonIcon;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private bool isAnimating;
    private CanvasGroup settingsCanvasGroup;
    private const string MUTE_KEY = "IsMuted";

    private void Start()
    {
        if (settingsPanel != null)
        {
            settingsCanvasGroup = settingsPanel.GetComponent<CanvasGroup>();
            settingsPanel.SetActive(false);
        }

        if (creditPanel != null)
            creditPanel.SetActive(false);

        ApplySavedAudioState();
    }

    public void OpenSettings()
    {
        if (isAnimating || settingsPanel == null) return;

        ApplySavedAudioState();
        settingsPanel.SetActive(true); // Animasi buka ditangani LevelCompleteAnimator
    }

    public void CloseSettings()
        {
            ClosePanelAnimated(settingsPanel, settingsCanvasGroup);
        }

    public void OpenCredits()
    {
        if (creditPanel != null)
            creditPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditPanel == null) return;
        CanvasGroup creditCG = creditPanel.GetComponent<CanvasGroup>();
        ClosePanelAnimated(creditPanel, creditCG);
    }

    private void ClosePanelAnimated(GameObject panel, CanvasGroup canvasGroup)
    {
        if (isAnimating || panel == null || !panel.activeSelf) return;

        isAnimating = true;

        Tween.StopAll(panel.transform);
        if (canvasGroup != null)
        {
            Tween.StopAll(canvasGroup);
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            Tween.Alpha(canvasGroup, endValue: 0f, duration: closeDuration, useUnscaledTime: true);
        }

        Tween.Scale(panel.transform, endValue: Vector3.one * 0.8f, duration: closeDuration, ease: closeEase, useUnscaledTime: true)
            .OnComplete(() =>
            {
                panel.SetActive(false);

                if (canvasGroup != null)
                {
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;
                }

                isAnimating = false;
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

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    
}