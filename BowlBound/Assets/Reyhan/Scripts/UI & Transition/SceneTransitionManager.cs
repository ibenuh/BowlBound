using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PrimeTween;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("Wipe Settings")]
    [SerializeField] private Image wipeImage;
    [SerializeField] private float wipeDuration = 0.45f;
    [SerializeField] private Ease wipeInEase = Ease.InOutQuart;
    [SerializeField] private Ease wipeOutEase = Ease.InOutQuart;

    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (wipeImage != null)
        {
            wipeImage.type = Image.Type.Filled;
            wipeImage.fillMethod = Image.FillMethod.Horizontal;
            wipeImage.fillAmount = 0f;
            wipeImage.raycastTarget = false;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (wipeImage != null)
            Tween.StopAll(wipeImage);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (wipeImage == null) return;

        // Wipe Out: membuka layar dari kiri ke kanan (origin di kanan, menyusut ke 0)
        wipeImage.fillOrigin = (int)Image.OriginHorizontal.Right;
        wipeImage.fillAmount = 1f;
        wipeImage.raycastTarget = true;

        Tween.UIFillAmount(wipeImage, endValue: 0f, duration: wipeDuration, ease: wipeOutEase, useUnscaledTime: true)
            .OnComplete(() =>
            {
                wipeImage.raycastTarget = false;
                isTransitioning = false;
            });
    }

    public void TransitionToScene(string sceneName)
    {
        if (isTransitioning || string.IsNullOrEmpty(sceneName)) return;

        if (wipeImage == null)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
            return;
        }

        isTransitioning = true;
        wipeImage.raycastTarget = true;

        // Wipe In: menutup layar dari kiri ke kanan (origin di kiri, penuh ke 1)
        wipeImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        wipeImage.fillAmount = 0f;

        Tween.UIFillAmount(wipeImage, endValue: 1f, duration: wipeDuration, ease: wipeInEase, useUnscaledTime: true)
            .OnComplete(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(sceneName);
            });
    }
}