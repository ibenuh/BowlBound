using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject infoPanel; // Panel Credits / How to Play untuk tombol 'i'

    [Header("Audio Toggle (Optional Sprite Swap)")]
    [SerializeField] private Image soundButtonIcon;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private const string MUTE_KEY = "IsMuted";

    private void Start()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (infoPanel != null) infoPanel.SetActive(false);

        ApplySavedAudioState();
    }

    public void OpenSettings()
    {
        ApplySavedAudioState();
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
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

    public void ToggleInfoPanel()
    {
        if (infoPanel != null)
            infoPanel.SetActive(!infoPanel.activeSelf);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game dipanggil!");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}