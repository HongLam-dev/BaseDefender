
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
class BuildingButton:MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameTxt;
    [SerializeField] Image background;
    public void SetBuilding(BuildingData data)
    {
        nameTxt.text = data.buildingName;
        icon.sprite = data.icon;
    }

    public void SetBackground(Sprite sprite)
    {
        background.sprite = sprite;
    }
}
