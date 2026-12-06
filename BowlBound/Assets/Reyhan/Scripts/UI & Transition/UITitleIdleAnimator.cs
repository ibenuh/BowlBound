using UnityEngine;
using PrimeTween;

public class UITitleIdleAnimator : MonoBehaviour
{
    [Header("Float (Naik-Turun)")]
    [SerializeField] private bool enableFloat = true;
    [SerializeField] private float floatDistance = 12f;
    [SerializeField] private float floatDuration = 1.6f;

    [Header("Breathing (Scale)")]
    [SerializeField] private bool enableScale = true;
    [SerializeField] private float scaleMultiplier = 1.04f;
    [SerializeField] private float scaleDuration = 2.0f;

    [Header("Tilt (Miring Tipis)")]
    [SerializeField] private bool enableTilt = true;
    [SerializeField] private float tiltAngle = 2.5f;
    [SerializeField] private float tiltDuration = 2.4f;

    private RectTransform rectTransform;
    private Vector2 initialPos;
    private Vector3 initialScale;
    private Quaternion initialRot;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        initialPos = rectTransform.anchoredPosition;
        initialScale = rectTransform.localScale;
        initialRot = rectTransform.localRotation;
    }

    private void OnEnable()
    {
        // Reset ke posisi awal sebelum mulai animasi
        rectTransform.anchoredPosition = initialPos;
        rectTransform.localScale = initialScale;
        rectTransform.localRotation = initialRot;

        if (enableFloat)
        {
            Tween.UIAnchoredPositionY(
                rectTransform,
                endValue: initialPos.y + floatDistance,
                duration: floatDuration,
                ease: Ease.InOutSine,
                cycles: -1,
                cycleMode: CycleMode.Yoyo,
                useUnscaledTime: true
            );
        }

        if (enableScale)
        {
            Tween.Scale(
                rectTransform,
                endValue: initialScale * scaleMultiplier,
                duration: scaleDuration,
                ease: Ease.InOutSine,
                cycles: -1,
                cycleMode: CycleMode.Yoyo,
                useUnscaledTime: true
            );
        }

        if (enableTilt)
        {
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, -tiltAngle);
            Tween.LocalRotation(
                rectTransform,
                endValue: Quaternion.Euler(0f, 0f, tiltAngle),
                duration: tiltDuration,
                ease: Ease.InOutSine,
                cycles: -1,
                cycleMode: CycleMode.Yoyo,
                useUnscaledTime: true
            );
        }
    }

    private void OnDisable()
    {
        Tween.StopAll(rectTransform);
    }
}