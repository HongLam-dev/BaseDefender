using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image delayedHealthFill;
    [SerializeField] private float catchUpSpeed = 0.5f;
    [SerializeField] private FloatingTextManager floatingTextManager;

    private Health playerHealth;
    private Coroutine healthBarCoroutine;

    private void Awake()
    {
        if (player != null)
            playerHealth = player.GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (playerHealth == null && player != null)
            playerHealth = player.GetComponent<Health>();
        if (playerHealth == null)
            return;

        playerHealth.OnHealthChange += HandleHealthChange;
        UpdateHealthUI();
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChange -= HandleHealthChange;
        if (healthBarCoroutine != null)
        {
            StopCoroutine(healthBarCoroutine);
            healthBarCoroutine = null;
        }
    }

    private void HandleHealthChange(HealthChangeInfo info)
    {
        if (floatingTextManager != null)
            floatingTextManager.InitializeHealthText(info.health.transform.position, info.Amount, false);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (playerHealth == null)
            return;

        float targetFill = playerHealth.MaxHealth > 0
            ? (float)playerHealth.CurrentHealth / playerHealth.MaxHealth
            : 0f;

        if (healthFill != null)
            healthFill.fillAmount = targetFill;
        if (healthText != null)
            healthText.text = $"{playerHealth.CurrentHealth}/{playerHealth.MaxHealth}";

        if (delayedHealthFill == null)
            return;
        if (healthBarCoroutine != null)
            StopCoroutine(healthBarCoroutine);
        healthBarCoroutine = StartCoroutine(AnimateDelayedHealth(targetFill));
    }

    private IEnumerator AnimateDelayedHealth(float targetFill)
    {
        yield return new WaitForSeconds(0.4f);

        while (delayedHealthFill != null && delayedHealthFill.fillAmount > targetFill)
        {
            delayedHealthFill.fillAmount = Mathf.MoveTowards(
                delayedHealthFill.fillAmount,
                targetFill,
                catchUpSpeed * Time.deltaTime);
            yield return null;
        }

        if (delayedHealthFill != null)
            delayedHealthFill.fillAmount = targetFill;
        healthBarCoroutine = null;
    }
}
