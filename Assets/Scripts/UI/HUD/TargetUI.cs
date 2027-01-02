using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed class TargetUI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Image workDetailIcon;
    [SerializeField] private TMP_Text workDetailTxt;
    [SerializeField] private Image workProgressFill;
    [SerializeField] private Button workButton;
    [SerializeField] private Sprite lumberingIcon;
    [SerializeField] private Sprite buildingIcon;
    [SerializeField] private Sprite miningIcon;
    [SerializeField] private Image workButtonIcon;
    [SerializeField] private Vector3 targetIndicatorOffset;
    [SerializeField] private PingPongAroundCenter targetIndicator;

    private PlayerInteraction interaction;

    private void Awake()
    {
        if (player != null)
            interaction = player.GetComponent<PlayerInteraction>();
    }

    private void OnEnable()
    {
        if (interaction == null && player != null)
            interaction = player.GetComponent<PlayerInteraction>();
        if (interaction == null)
            return;

        interaction.OnTargetWorkChange += HandleTargetChanged;
        interaction.OnNearByWorkProgress += UpdateTargetProgress;
    }

    private void OnDisable()
    {
        if (interaction == null)
            return;

        interaction.OnTargetWorkChange -= HandleTargetChanged;
        interaction.OnNearByWorkProgress -= UpdateTargetProgress;
    }

    private void HandleTargetChanged(IWork target)
    {
        if (target == null)
        {
            HideTarget();
            return;
        }

        WorkInfo info = target.GetWorkInfo();
        ShowTarget(
            info.position,
            info.icon,
            GetInteractionIcon(info.type),
            info.originalWorkload,
            info.remainingWorkload);
    }

    private Sprite GetInteractionIcon(WorkType type)
    {
        return type switch
        {
            WorkType.Lumbering => lumberingIcon,
            WorkType.Mining => miningIcon,
            WorkType.Building => buildingIcon,
            _ => null
        };
    }

    private void UpdateTargetProgress(int remainingWorkload)
    {
        if (workDetailTxt != null)
            workDetailTxt.text = remainingWorkload.ToString();
    }

    private void HideTarget()
    {
        HideTargetIndicator();
        SetTargetVisible(false);
    }

    private void SetTargetVisible(bool visible)
    {
        if (workDetailTxt != null)
            workDetailTxt.gameObject.SetActive(visible);
        if (workDetailIcon != null)
            workDetailIcon.gameObject.SetActive(visible);
        if (workButton != null)
            workButton.gameObject.SetActive(visible);
        if (workProgressFill != null && workProgressFill.transform.parent != null)
            workProgressFill.transform.parent.gameObject.SetActive(visible);
    }

    public void ShowTarget(Vector3 position, Sprite targetIcon, Sprite interactionIcon, int maxProgress, int remainingProgress)
    {
        SetTargetIndicator(position);
        if (workDetailIcon != null)
            workDetailIcon.sprite = targetIcon;
        if (workButtonIcon != null)
            workButtonIcon.sprite = interactionIcon;
        if (workDetailTxt != null)
            workDetailTxt.text = remainingProgress.ToString();
        if (workProgressFill != null)
        {
            workProgressFill.fillAmount = maxProgress > 0 ? (float)remainingProgress / maxProgress : 0f;
            if (workProgressFill.transform.parent != null && Camera.main != null)
                workProgressFill.transform.parent.position = Camera.main.WorldToScreenPoint(position);
        }
        SetTargetVisible(true);
    }

    public void SetTargetIndicator(Vector3 position)
    {
        if (targetIndicator == null)
            return;

        targetIndicator.SetPosition(position + targetIndicatorOffset);
        targetIndicator.gameObject.SetActive(true);
    }

    public void HideTargetIndicator()
    {
        if (targetIndicator != null)
            targetIndicator.gameObject.SetActive(false);
    }
}
