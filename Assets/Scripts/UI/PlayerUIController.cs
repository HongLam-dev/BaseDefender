using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIController : MonoBehaviour
{
    [Header("Skill")]
    [SerializeField] private SkillSlot[] skillSlots;
    [SerializeField] Transform player;
    IReadOnlyList<SkillRuntime> skills;

    [Header("Work configuration")]
    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text stoneText;
    [SerializeField] private TMP_Text crystalText;
    [SerializeField] private TMP_Text soulText;

    [SerializeField] private Image workDetailIcon;
    [SerializeField] private TMP_Text workDetailTxt;
    [SerializeField] private Image workProgressFill;

    [SerializeField] private Button workButton;
    [SerializeField] Sprite lumberingIcon;
    [SerializeField] Sprite buildingIcon;
    [SerializeField] Sprite miningIcon;
    [SerializeField] Image workButtonIcon;

    private PlayerInteraction interaction;

    [SerializeField] private Vector3 targetIndicatorOffset;

    [SerializeField] private PingPongAroundCenter targetIndicator;

    [SerializeField] private Inventory playerInventory;

    [Header("Stats")]
    private Health playerHealth;
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image delayedHealthFill;
    [SerializeField] private float catchUpSpeed = 0.5f;
    [SerializeField] private FloatingTextManager floatingTextManager;
    private Coroutine healthBarCoroutine;


    private void Start()
    {

        playerHealth = player.GetComponent<Health>();
        interaction = player.GetComponent<PlayerInteraction>();
        playerInventory = player.GetComponent<Inventory>();

        playerHealth.OnHealthChange += HandleHealthChange;
        interaction.OnTargetWorkChange += HandleTargetWorkChange;
        interaction.OnNearByWorkProgress+= UpdateWorkloadUI;
        playerInventory.OnResourceAdded+=HandleResourceAdded;

        ClearResourceUI();
        UpdateHealthUI();

        this.skills = player.GetComponent<PlayerCombat>().Skills;
        for (int i = 0; i < skillSlots.Length; i++)
        {
            if (i >= skills.Count)
            {
                skillSlots[i].gameObject.SetActive(false);
            }
            else
            {
                int skillIndex=i;
                skillSlots[skillIndex].gameObject.SetActive(true);
                skillSlots[skillIndex].SetSkill(skills[skillIndex].originSkillData.Icon);
                skills[skillIndex].OnCurrentSkillChanged += newSkillData => HandleSkillChange(newSkillData, skillSlots[skillIndex]);
            }
        }

    }

    void Update()
    {
        for (int i = 0; i < skills.Count(); i++)
        {
            if (skills[i].nextComboWindowTimer>0)
                skillSlots[i].UpdateComboWindowIndicator(skills[i].nextComboWindowTimer, skills[i].originSkillData.ComboWindow);
            else
                skillSlots[i].UpdateCooldownUI(skills[i].CooldownRemaining, skills[i].SkillCooldown);
        }
    }

    void HandleSkillChange(SkillBase newSkillData,SkillSlot skillSlot)
    {
        skillSlot.SetSkill(newSkillData.Icon);
    }

    private void ClearResourceUI()
    {
        UpdateCrystalUI(0);
        UpdateStoneUI(0);
        UpdateSoulUI(0);
        UpdateWoodUI(0);
    }

    private void HandleHealthChange(HealthChangeInfo info)
    {
        floatingTextManager.InitializeHealthText(
        info.health.transform.position,
        info.Amount,false
    );
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        float targetFill = (float)playerHealth.CurrentHealth
                           / playerHealth.MaxHealth;

        healthFill.fillAmount = targetFill;

        healthText.text = $"{playerHealth.CurrentHealth}/{playerHealth.MaxHealth}";

        if (healthBarCoroutine != null)
            StopCoroutine(healthBarCoroutine);

        healthBarCoroutine = StartCoroutine(
            AnimateDelayedHealth(targetFill)
        );
    }
    private IEnumerator AnimateDelayedHealth(float targetFill)
    {
        yield return new WaitForSeconds(0.4f);

        while (delayedHealthFill.fillAmount > targetFill)
        {
            delayedHealthFill.fillAmount = Mathf.MoveTowards(
                delayedHealthFill.fillAmount,
                targetFill,
                catchUpSpeed * Time.deltaTime
            );

            yield return null;
        }

        delayedHealthFill.fillAmount = targetFill;
        healthBarCoroutine = null;
    }
    public void UpdateWoodUI(int amount)
    {
        woodText.text = amount.ToString();
    }
    public void UpdateCrystalUI(int amount)
    {
        crystalText.text = amount.ToString();
    }
    public void UpdateStoneUI(int amount)
    {
        stoneText.text = amount.ToString();
    }
    public void UpdateSoulUI(int amount)
    {
        soulText.text = amount.ToString();
    }

    private void DisplayWorkDetail(int maxWorkload,int remainingWorkload, Sprite icon,Vector3 workPosition)
    {
        workDetailTxt.text = remainingWorkload.ToString();
        workDetailIcon.sprite = icon;
        workProgressFill.fillAmount = (float)remainingWorkload / maxWorkload;
        workProgressFill.transform.parent.position = Camera.main.WorldToScreenPoint(workPosition);

        workDetailTxt.gameObject.SetActive(true);
        workDetailIcon.gameObject.SetActive(true);
        workButton.gameObject.SetActive(true);
        workProgressFill.transform.parent.gameObject.SetActive(true);
    }

    private void UpdateWorkloadUI(int remainingWorkload)
    {
        workDetailTxt.text = remainingWorkload.ToString();
    }

    private void HideWorkDetail()
    {
        workDetailTxt.gameObject.SetActive(false);
        workDetailIcon.gameObject.SetActive(false);
        workButton.gameObject.SetActive(false);
        workProgressFill.transform.parent.gameObject.SetActive(false);
    }

    private void HandleTargetWorkChange(IWork work)
    {
        if(work!=null)
        {
            WorkInfo info = work.GetWorkInfo();
            SetTargetIndicator(info.position);
            switch(work.GetWorkInfo().type)
            {
                case WorkType.Lumbering:
                    workButtonIcon.sprite = lumberingIcon;
                    break;
                case WorkType.Mining:
                    workButtonIcon.sprite = miningIcon;
                    break;
                case WorkType.Building:
                    workButtonIcon.sprite = buildingIcon;
                    break;
            }

            DisplayWorkDetail(info.originalWorload,info.remainingWorkload,info.icon,info.position);
        }
        else
        {
            HideTargetIndicator();
            HideWorkDetail();
        }
    }

    private void HandleResourceAdded(ItemStack resource)
    {
        switch(resource.item.id)
        {
            case "resource_wood":
                UpdateWoodUI(playerInventory.GetItemAmount(resource.item.id));
                break;
            case "resource_stone":
                UpdateStoneUI(playerInventory.GetItemAmount(resource.item.id));
                break;
            case "resource_crystal":
                UpdateCrystalUI(playerInventory.GetItemAmount(resource.item.id));
                break;
            case "resource_soul":
                UpdateSoulUI(playerInventory.GetItemAmount(resource.item.id));
                break;
        }
    }

    public void SetTargetIndicator(Vector3 position)
    {
        targetIndicator.SetPosition(position + targetIndicatorOffset);
        targetIndicator.gameObject.SetActive(true);

    }

    public void HideTargetIndicator()
    {
        targetIndicator.gameObject.SetActive(false);
    }
}
