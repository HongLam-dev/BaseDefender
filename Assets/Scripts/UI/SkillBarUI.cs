using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class SkillBarUI : MonoBehaviour
{
    [SerializeField] private SkillSlot[] skillSlots;
    [SerializeField] private Transform player;

    private PlayerCombat playerCombat;
    private IReadOnlyList<SkillRuntime> skills;
    private Action<SkillBase>[] skillChangeHandlers;
    private bool hasStarted;

    private void Awake()
    {
        if (player != null)
            playerCombat = player.GetComponent<PlayerCombat>();
    }

    private void OnEnable()
    {
        if (playerCombat == null && player != null)
            playerCombat = player.GetComponent<PlayerCombat>();
        if (hasStarted)
            BindSkills();
    }

    private void Start()
    {
        hasStarted = true;
        BindSkills();
    }

    private void OnDisable()
    {
        UnbindSkills();
    }

    private void BindSkills()
    {
        if (playerCombat == null || skillSlots == null)
            return;

        skills = playerCombat.Skills;
        skillChangeHandlers = new Action<SkillBase>[skillSlots.Length];
        for (int i = 0; i < skillSlots.Length; i++)
        {
            SkillSlot slot = skillSlots[i];
            if (slot == null)
                continue;

            if (i >= skills.Count)
            {
                slot.gameObject.SetActive(false);
                continue;
            }

            int skillIndex = i;
            SkillRuntime skill = skills[skillIndex];
            slot.gameObject.SetActive(true);
            slot.SetSkill(skill.originSkillData.Icon);
            skillChangeHandlers[skillIndex] = newSkillData => slot.SetSkill(newSkillData.Icon);
            skill.OnCurrentSkillChanged += skillChangeHandlers[skillIndex];
        }
    }

    private void UnbindSkills()
    {
        if (skills != null && skillChangeHandlers != null)
        {
            int count = Mathf.Min(skills.Count, skillChangeHandlers.Length);
            for (int i = 0; i < count; i++)
            {
                if (skillChangeHandlers[i] != null)
                    skills[i].OnCurrentSkillChanged -= skillChangeHandlers[i];
            }
        }

        skills = null;
        skillChangeHandlers = null;
    }

    private void Update()
    {
        if (skills == null || skillSlots == null)
            return;

        int count = Mathf.Min(skills.Count, skillSlots.Length);
        for (int i = 0; i < count; i++)
        {
            if (skillSlots[i] == null || !skillSlots[i].gameObject.activeSelf)
                continue;

            SkillRuntime skill = skills[i];
            if (skill.nextComboWindowTimer > 0)
                skillSlots[i].UpdateComboWindowIndicator(skill.nextComboWindowTimer, skill.originSkillData.ComboWindow);
            else
                skillSlots[i].UpdateCooldownUI(skill.CooldownRemaining, skill.SkillCooldown);
        }
    }
}
