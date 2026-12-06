using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PrimeTween;

public class InGameHUD : MonoBehaviour
{
    [Serializable]
    public struct AbilitySlot
    {
        public PlayerAbility ability;
        public Image buttonImage;
    }

    [Header("Checkpoint Progress")]
    [SerializeField] private TMP_Text checkpointText;
    [SerializeField] private RectTransform checkpointIcon;

    [Header("Ability Indicators")]
    [SerializeField] private List<AbilitySlot> abilitySlots = new List<AbilitySlot>();
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color sacrificedColor = new Color(0.4f, 0.4f, 0.4f, 0.45f);
    

    public void UpdateCheckpointProgress(int current, int total)
    {
        if (checkpointText != null)
            checkpointText.text = $"{current} / {total}";

        if (checkpointIcon != null)
            Tween.PunchScale(checkpointIcon, strength: Vector3.one * 0.2f, duration: 0.25f, useUnscaledTime: true);
    }

    public void SetAbilitySacrificed(PlayerAbility ability, bool isSacrificed)
    {
        foreach (var slot in abilitySlots)
        {
            if (slot.ability == ability && slot.buttonImage != null)
            {
                Color targetColor = isSacrificed ? sacrificedColor : activeColor;
                Tween.Color(slot.buttonImage, targetColor, duration: 0.2f, useUnscaledTime: true);

                if (isSacrificed)
                    Tween.PunchScale(slot.buttonImage.rectTransform, strength: Vector3.one * -0.15f, duration: 0.25f, useUnscaledTime: true);

                break;
            }
        }
    }

    public void ResetAllAbilities()
    {
        foreach (var slot in abilitySlots)
        {
            if (slot.buttonImage != null)
                slot.buttonImage.color = activeColor;
        }
    }
}