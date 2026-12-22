using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlot : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] Image cooldown;

    [SerializeField] TMP_Text cooldownTxt;
    [SerializeField] Image comboWindowIndicator;
    public void UpdateCooldownUI(float currentCooldown,float maxCooldown)
    {
        cooldown.fillAmount = currentCooldown / maxCooldown;
        comboWindowIndicator.fillAmount = 0;
        if (currentCooldown <= 0)
        { 
            cooldownTxt.gameObject.SetActive(false);
            return;
        }
        cooldownTxt.gameObject.SetActive(true);
        cooldownTxt.text = ((int)currentCooldown+1).ToString();
    }

    public void UpdateComboWindowIndicator(float currentTime, float maxTime)
    {
        cooldown.fillAmount = 0;
        cooldownTxt.gameObject.SetActive(false);
        comboWindowIndicator.fillAmount = currentTime / maxTime;
    }

    public void SetSkill(Sprite icon)
    {
        this.icon.sprite = icon;
        cooldownTxt.gameObject.SetActive(false);
        cooldown.fillAmount = 0;
    }
}
