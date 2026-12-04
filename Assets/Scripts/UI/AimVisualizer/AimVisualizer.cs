using System;
using UnityEngine;
using UnityEngine.UI;
public class AimVisualizer:MonoBehaviour
{
    [SerializeField] LineVisualizer lineVisualier;
    [SerializeField] InputManager inputManager;
    [SerializeField] DashedCircle rangeCircle;
    [SerializeField] ConeVisualizer coneVisualizer;
    private BaseAimShapeVisualizer activeVisualizer;
    private PlayerCombat combat;
    private Action<Vector2>[] dragCallbacks;
    private Action<Vector2>[] releaseCallbacks;
    private Action<Vector2>[] disabledCallbacks;

    private void Start()
    {
        combat = inputManager.player.GetComponent<PlayerCombat>();

        int count = combat.Skills.Count;

        dragCallbacks = new Action<Vector2>[count];
        releaseCallbacks = new Action<Vector2>[count];
        disabledCallbacks = new Action<Vector2>[count];

        for (int i = 0; i < count; i++)
        {
            int skillIndex = i;

            dragCallbacks[i] = input =>
                Draw(
                    combat.transform.position,
                    input,
                    combat.Skills[skillIndex].skillData
                );

            releaseCallbacks[i] = StopDrawing;
            disabledCallbacks[i] = StopDrawing;

            inputManager.skillJoysticks[i].OnJoystickDrag += dragCallbacks[i];
            inputManager.skillJoysticks[i].OnReleaseDrag += releaseCallbacks[i];
            inputManager.skillJoysticks[i].OnDisabled += disabledCallbacks[i];
        }
    }

    private void Draw(Vector3 position,Vector2 input,SkillBase skill)
   {
        if(!activeVisualizer)
        {
            rangeCircle.gameObject.SetActive(true);
            rangeCircle.SetRadius(skill.CastRange);
            activeVisualizer = lineVisualier;
            if (skill.geometry != null)
            {
                switch (skill.geometry.Shape)
                {
                    case GeometryShape.Line:
                        activeVisualizer = lineVisualier;
                        break;
                    case GeometryShape.Cone:
                        activeVisualizer = coneVisualizer;
                        break;
                }
            }
            activeVisualizer.gameObject.SetActive(true);
        }
        activeVisualizer.Draw(position,input,skill);
        rangeCircle.transform.position = position;
        activeVisualizer.transform.position = position;
    }

    private void StopDrawing(Vector2 lastInput)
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
            inputManager.skillJoysticks[i].OnReleaseDrag -= releaseCallbacks[i];
            inputManager.skillJoysticks[i].OnDisabled -= disabledCallbacks[i];
        }
    }

}
