using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;

public class CameraModeManager : MonoBehaviour
{
    [SerializeField] CameraPerspective perspective = CameraPerspective.TopDown;
    [SerializeField] private TopDownCameraController topDown;
    [SerializeField] private ThirdPersonCameraController thirdPerson;
    [SerializeField] private PlayerFollowCamera followCamera;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Vector3 topDownPosition;
    [SerializeField] private Vector3 thirdPersonPosition;
    [SerializeField] private Vector3 topDownRotation;
    [SerializeField] private Vector3 thirdPersonRotation;
    [SerializeField] Camera currentCamera;

    private void Start()
    {
        SetTopDown();
    }

    public void TogglePerspective()
    {
        if(perspective==CameraPerspective.TopDown)
        {
            perspective = CameraPerspective.ThirdPerson;
            SetThirdPerson();
        }
        else
        {
            perspective = CameraPerspective.TopDown;
            SetTopDown();
        }
    }

    public void SetTopDown()
    {
        topDown.enabled = true;
        thirdPerson.enabled = false;
        currentCamera.orthographic = true;
        followCamera.SetOffset(topDownPosition,topDownRotation) ;
    }

    public void SetThirdPerson()
    {
        topDown.enabled = false;
        thirdPerson.enabled = true;
        currentCamera.orthographic = false;
        followCamera.SetOffset(thirdPersonPosition, thirdPersonRotation);
    }
}