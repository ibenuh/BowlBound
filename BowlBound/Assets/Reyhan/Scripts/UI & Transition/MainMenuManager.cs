using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PrimeTween;

public class MainMenuManager : MonoBehaviour
{
    [Serializable]
    public struct LevelButtonItem
    {
        public int levelNumber;          // 1, 2, 3, 4, 5
        public string sceneName;         // "Level_01", "Level_02", dst.
        public Button button;
        public GameObject unlockedVisual; // Grup visual oranye (Play icon + label oranye)
        public GameObject lockedVisual;   // Grup visual abu-abu (Gembok + label abu-abu)
    }

    [Header("Panels")]
    [SerializeField] private CanvasGroup mainMenuPanel;
    [SerializeField] private CanvasGroup levelSelectPanel;
    [SerializeField] private float panelFadeDuration = 0.2f;

    [Header("Level Select")]
    [SerializeField] private LevelButtonItem[] levelButtons;
    [SerializeField] private bool unlockAllForTesting = false; // Centang di Inspector kalau mau tes semua level

    private const string UNLOCKED_LEVEL_KEY = "UnlockedLevel";

    private void Start()
    {
        Time.timeScale = 1f;

        // Pastikan mulai di Main Menu
        SetPanelImmediate(mainMenuPanel, true);
        SetPanelImmediate(levelSelectPanel, false);

        RefreshLevelButtons();
    }

    public void OpenLevelSelect()
    {
        RefreshLevelButtons();
        SwitchPanel(mainMenuPanel, levelSelectPanel);
    }

    public void BackToMainMenu()
    {
        SwitchPanel(levelSelectPanel, mainMenuPanel);
    }

    public void LoadLevel(string sceneName)
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void RefreshLevelButtons()
    {
        int unlockedLevel = PlayerPrefs.GetInt(UNLOCKED_LEVEL_KEY, 1);

        Debug.Log($"[MainMenu] UnlockedLevel di PlayerPrefs: {unlockedLevel}");

        foreach (var item in levelButtons)
        {
            bool isUnlocked = unlockAllForTesting || item.levelNumber <= unlockedLevel;

            if (item.button != null)
            {
                item.button.interactable = isUnlocked;
                item.button.onClick.RemoveAllListeners();

                if (isUnlocked)
                {
                    string targetScene = item.sceneName;
                    item.button.onClick.AddListener(() => LoadLevel(targetScene));
                }
            }

            if (item.unlockedVisual != null) item.unlockedVisual.SetActive(isUnlocked);
            if (item.lockedVisual != null) item.lockedVisual.SetActive(!isUnlocked);
        }
    }

    private void SwitchPanel(CanvasGroup fromPanel, CanvasGroup toPanel)
    {
        if (fromPanel != null)
        {
            fromPanel.interactable = false;
            fromPanel.blocksRaycasts = false;
            Tween.Alpha(fromPanel, 0f, panelFadeDuration, useUnscaledTime: true)
                .OnComplete(() => fromPanel.gameObject.SetActive(false));
        }

        if (toPanel != null)
        {
            toPanel.gameObject.SetActive(true);
            toPanel.alpha = 0f;
            toPanel.interactable = true;
            toPanel.blocksRaycasts = true;
            Tween.Alpha(toPanel, 1f, panelFadeDuration, useUnscaledTime: true);
        }
    }

    private void SetPanelImmediate(CanvasGroup panel, bool isVisible)
    {
        if (panel == null) return;
        panel.gameObject.SetActive(isVisible);
        panel.alpha = isVisible ? 1f : 0f;
        panel.interactable = isVisible;
        panel.blocksRaycasts = isVisible;
    }

    // Helper statis agar bisa dipanggil dari LevelCompletionManager saat level tamat
    public static void UnlockNextLevel(int nextLevelNumber)
    {
        int currentUnlocked = PlayerPrefs.GetInt(UNLOCKED_LEVEL_KEY, 1);
        if (nextLevelNumber > currentUnlocked)
        {
            PlayerPrefs.SetInt(UNLOCKED_LEVEL_KEY, nextLevelNumber);
            PlayerPrefs.Save();
        }
    }
}