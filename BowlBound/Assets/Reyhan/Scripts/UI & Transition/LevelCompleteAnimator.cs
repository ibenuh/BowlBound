using UnityEngine;
using PrimeTween;
using UnityEngine.UI;


[RequireComponent(typeof(CanvasGroup))]
public class LevelCompleteAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private float startScale = 0.8f;
    [SerializeField] private PrimeTween.Ease scaleEase = PrimeTween.Ease.OutBack;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        // Reset kondisi awal
        canvasGroup.alpha = 0f;
        rectTransform.localScale = Vector3.one * startScale;

        // useUnscaledTime: true wajib agar animasi tetap jalan saat Time.timeScale = 0
        Tween.Alpha(canvasGroup, endValue: 1f, duration: duration, useUnscaledTime: true);
        Tween.Scale(rectTransform, endValue: Vector3.one, duration: duration, ease: scaleEase, useUnscaledTime: true);
    }

    private void OnDisable()
    {
        // Hentikan tween saat panel dimatikan atau pindah scene
        Tween.StopAll(canvasGroup);
        Tween.StopAll(rectTransform);
    }
}

