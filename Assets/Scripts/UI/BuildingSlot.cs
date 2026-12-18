
using TMPro;
using UnityEngine;
using UnityEngine.UI;
class BuildingSlot:MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameTxt;
    [SerializeField] Transform requiredResourcesContainer;

    public void SetBuilding(BuildingData data)
    {
        icon.sprite = data.icon;
        nameTxt.text = data.name;

    }
}

