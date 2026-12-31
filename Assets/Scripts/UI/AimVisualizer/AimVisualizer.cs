using System;
using UnityEngine;
using UnityEngine.UI;
public class AimVisualizer:MonoBehaviour
{
    [SerializeField] LineVisualizer lineVisualier;
    [SerializeField] InputManager inputManager;
    [SerializeField] DashedCircle rangeCircle;
    [SerializeField] ConeVisualizer coneVisualizer;
    [SerializeField] CircleVisualizer circleVisualizer;
    [SerializeField] TargetSelectVisualizer targetSelectVisualizer;
    private BaseAimShapeVisualizer activeVisualizer;
    private PlayerCombat combat;
    private Action<Vector2>[] dragCallbacks;
    private Action<Vector2, Vector2>[] releaseCallbacks;
    private Action<Vector2>[] disabledCallbacks;

    private void Start()
    {
        combat = inputManager.player.GetComponent<PlayerCombat>();

        int count = combat.Skills.Count;

        dragCallbacks = new Action<Vector2>[count];
        releaseCallbacks = new Action<Vector2,Vector2>[count];
        disabledCallbacks = new Action<Vector2>[count];

        for (int i = 0; i < count; i++)
        {
            int skillIndex = i;

            dragCallbacks[i] = input =>
                Draw(
                    combat,
                    input,
                    combat.Skills[skillIndex].CurrentSkillData
                );

            releaseCallbacks[i] = StopDrawing;
            disabledCallbacks[i] = lastDirection=> StopDrawing(Vector2.zero,lastDirection);

            inputManager.skillJoysticks[i].OnJoystickDrag += dragCallbacks[i];
            inputManager.skillJoysticks[i].OnJoystickReleased += releaseCallbacks[i];
            inputManager.skillJoysticks[i].OnDisabled += disabledCallbacks[i];
        }
    }

    private void Draw(ISkillCaster caster,Vector2 input,SkillBase skill)
   {
        if(!activeVisualizer)
        {
            rangeCircle.gameObject.SetActive(true);
            rangeCircle.SetRadius(skill.EffectiveRange);
            activeVisualizer = targetSelectVisualizer;
            if (skill.SkillGeometry!= null)
            {
                switch (skill.SkillGeometry.Shape)
                {
                    case GeometryShape.Line:
                        activeVisualizer = lineVisualier;
                        break;
                    case GeometryShape.Cone:
                        activeVisualizer = coneVisualizer;
                        break;
                    case GeometryShape.Circle:
                        activeVisualizer = circleVisualizer;
                        break;
                }
            }
            activeVisualizer.gameObject.SetActive(true);
        }
        Vector3 targetPosition = caster.CasterTransform.position;
        if (skill.OriginMode==SkillOriginMode.Caster)
        {
            activeVisualizer.Draw(caster, input, skill, caster.CasterTransform.position);

        }
        else
        {
            float distance = input.magnitude * skill.EffectiveRange;

            Vector3 direction = new Vector3(input.x, 0f, input.y);
            targetPosition = caster.CasterTransform.position + direction.normalized * distance;
            activeVisualizer.Draw(caster, input, skill, targetPosition);
        }

        activeVisualizer.transform.position = new Vector3(targetPosition.x, activeVisualizer.transform.position.y, targetPosition.z);
        rangeCircle.transform.position = new Vector3(caster.CasterTransform.position.x, activeVisualizer.transform.position.y, caster.CasterTransform.position.z);
    }

    private void StopDrawing(Vector2 releasePosition,Vector2 lastInput)
    {
        rangeCircle.gameObject.SetActive(false);
        if(activeVisualizer)
        {
            activeVisualizer.gameObject.SetActive(false);
            activeVisualizer = null;
        }
    }
    private void OnDestroy()
    {
        if (dragCallbacks == null) return;

        for (int i = 0; i < dragCallbacks.Length; i++)
        {
            inputManager.skillJoysticks[i].OnJoystickDrag -= dragCallbacks[i];
            inputManager.skillJoysticks[i].OnJoystickReleased -= releaseCallbacks[i];
            inputManager.skillJoysticks[i].OnDisabled -= disabledCallbacks[i];
        }
    }

}
