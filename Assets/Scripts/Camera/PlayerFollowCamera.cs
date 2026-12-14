using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerFollowCamera : MonoBehaviour
{

    [SerializeField] private Transform target;
    private Vector3 offsetPosition;
    private Vector3 offsetRotaton;

    [SerializeField] float followSpeed=5;
    [SerializeField] float lerpDistance = 0.1f;

    [SerializeField] Transform cameraPivot;

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 targetPostion = target.transform.position + offsetPosition;
          if (Vector3.Distance(cameraPivot.position - offsetPosition, target.position) > lerpDistance)
            {
                targetPostion = Vector3.Lerp(
                cameraPivot.position,
                targetPostion,
                followSpeed * Time.deltaTime
                );
            }
        cameraPivot.position = targetPostion;
    }

    public void SetOffset(Vector3 position, Vector3 rotation)
    {
        cameraPivot.eulerAngles = rotation;
        offsetPosition=position;
    }
}
