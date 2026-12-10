using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public Joystick[] skillJoysticks;

    [SerializeField] Joystick movementJoystick;
    
    public Transform player;

    private Character playerCharacter;
    private PlayerMovement movement;
    private PlayerCombat combat;
    private bool skillInputDisabled = false;

    private void Start()
    {
        playerCharacter = player.GetComponent<Character>();
        combat = player.GetComponent<PlayerCombat>();
        movement = player.GetComponent<PlayerMovement>();

        movementJoystick.OnJoystickDrag += movement.OnMove;
        movementJoystick.OnReleaseDrag += movement.OnIdle;
        movementJoystick.OnDisabled += movement.OnIdle;

        playerCharacter.OnStunned += DisableInput;
        playerCharacter.OnStunRecover += EnableInput;

        combat.OnBeginUsingSkill += HandleSkillUsing;
        combat.OnSkillFinish+=HandleSkillFinish;

        for (int i = 0; i < skillJoysticks.Length; i++)
        {                 
            int skillIndex = i;

            skillJoysticks[i].OnReleaseDrag +=
                input => combat.TryUseSkillWithManualAim(skillIndex, input);

            skillJoysticks[i].OnTap +=
                () => combat.TryUseSkillWithAutoTarget(skillIndex);
        }
    }

    private void DisableInput()
    {
        movementJoystick.enabled = false;
        foreach (Joystick joystick in skillJoysticks)
        {
            joystick.enabled = false;
        }
    }

    private void EnableInput()
    {
        movementJoystick.enabled = true;
        foreach (Joystick joystick in skillJoysticks)
        {
            joystick.enabled = true;
        }
    }

    private void HandleSkillUsing(object sender,CharacterCombat.SkillEventArgs args)
    {
        skillInputDisabled = true;
        DisableInput();
    }

    private void HandleSkillFinish()
    {
        if(skillInputDisabled)
        {
            skillInputDisabled = false;
            EnableInput();
        }
    }
}
