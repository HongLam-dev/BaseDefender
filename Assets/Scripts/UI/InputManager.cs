using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Windows;

public class InputManager : MonoBehaviour
{
    public Joystick[] skillJoysticks;

    [SerializeField] Joystick movementJoystick;
    [SerializeField] public Transform player;
    [SerializeField] private Transform cameraPivot;
    private Character playerCharacter;
    private PlayerMovement movement;
    private PlayerCombat combat;
    private bool skillInputDisabled = false;
    [SerializeField] private GraphicRaycaster graphicRaycaster;
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private GameObject cancelButton;
    private void Start()
    {
        playerCharacter = player.GetComponent<Character>();
        combat = player.GetComponent<PlayerCombat>();
        movement = player.GetComponent<PlayerMovement>();

        movementJoystick.OnJoystickDrag +=input=> movement.OnMove(GetMovementDirection(input));
        movementJoystick.OnJoystickReleased += HandleMovementJoystickRelease;
        movementJoystick.OnDisabled += lastDirection=>HandleMovementJoystickRelease(Vector2.zero,lastDirection);

        playerCharacter.OnStunned += DisableInput;
        playerCharacter.OnStunRecover += EnableInput;

        combat.OnBeginUsingSkill += HandleSkillUsing;
        combat.OnSkillFinish+=HandleSkillFinish;

        for (int i = 0; i < skillJoysticks.Length; i++)
        {                 
            int skillIndex = i;

            skillJoysticks[i].OnJoystickReleased +=
                (releasePosition,direction) => HandleSkillJoystickRelease(skillIndex,releasePosition,direction);

            skillJoysticks[i].OnTap +=
                () => combat.TryUseSkillWithAutoTarget(skillIndex);
            skillJoysticks[i].OnJoystickDrag += HandleSkillJoystickDrag;
        }

        cancelButton.gameObject.SetActive(false);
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

    private void HandleSkillJoystickRelease(int joystickIndex,Vector2 releasePosition, Vector2 direction)
    {
        if (!IsOverCancelButton(releasePosition))
            combat.TryUseSkillWithManualAim(joystickIndex, direction);
        cancelButton.gameObject.SetActive(false);
    }

    private void HandleMovementJoystickRelease(Vector2 releasePosition,Vector2 lastDirection)
    {
        movement.OnIdle();
    }

    private bool IsOverCancelButton(Vector2 screenPosition)
    {
        PointerEventData eventData = new(eventSystem)
        {
            position = screenPosition
        };

        List<RaycastResult> results = new();
        eventSystem.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            if (result.gameObject == cancelButton ||
                result.gameObject.transform.IsChildOf(cancelButton.transform))
            {
                return true;
            }
        }

        return false;
    }

    private void HandleSkillJoystickDrag(Vector2 direction)
    {
        cancelButton.gameObject.SetActive(true);
    }
    private Vector2 GetMovementDirection(Vector2 input)
    {
        Vector3 forward = cameraPivot.forward;
        Vector3 right = cameraPivot.right;

        // Ignore camera pitch.
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();
        Vector3 direction = forward * input.y + right * input.x;
        return new Vector2(direction.x,direction.z);
    }
}
