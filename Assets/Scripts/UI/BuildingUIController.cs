using TMPro;
using UnityEngine;
using UnityEngine.UI;
class BuildingUIController:MonoBehaviour
{
    [SerializeField] private TabController tabController;
    [SerializeField] Transform contentContainer;

    [SerializeField] TMP_Text categoryTitle;

    [SerializeField] Transform buidingDescriptionTab;
    [SerializeField] Button buildButton;
    [SerializeField] TMP_Text selectedBuildingName;
    [SerializeField] TMP_Text selecteddBuildingDescription;

    [SerializeField] BuildingButton buildingButtonPrefab;
    [SerializeField] Sprite normalButtonBackground;
    [SerializeField] Sprite selectedButtonBackground;
    [SerializeField] BuildingDatabase buildingDatabase;
    private BuildingButton currentSelectedButton;
    private void Start()
    {
        tabController.OnTabOpenned += index => LoadBuildingCategory((BuildingCategory)index);

        tabController.SelectTab(0);
    }

    private void LoadBuildingCategory(BuildingCategory buildingCategory)
    {
        ClearContent();
        buidingDescriptionTab.gameObject.SetActive(false);

        switch(buildingCategory)
        {
            case BuildingCategory.Residential:
                categoryTitle.text = "Residental";
                break;
            case BuildingCategory.Production:
                categoryTitle.text = "Production";
                break;
            case BuildingCategory.Defense:
                categoryTitle.text = "Defense";
                break;
            case BuildingCategory.Military:
                categoryTitle.text = "Military";
                break;
            case BuildingCategory.Special:
                categoryTitle.text = "Special";
                break;
        }

        foreach(BuildingData buildingData in buildingDatabase.GetBuildingsByCategory(buildingCategory))
        {
            GameObject buildingButtonObj=Instantiate(buildingButtonPrefab.gameObject,contentContainer);

            BuildingButton buildingButton = buildingButtonObj.GetComponent<BuildingButton>();
            buildingButton.SetBuilding(buildingData);
            buildingButton.SetBackground(normalButtonBackground);

            Button button = buildingButtonObj.GetComponent<Button>();
            button.onClick.AddListener(()=>HandleBuildingButtonClicked(buildingButton, buildingData));
        }
    }


    private void HandleBuildingButtonClicked(BuildingButton clickedButton,BuildingData buildingData)
    {
        buidingDescriptionTab.gameObject.SetActive(true);

        if(currentSelectedButton)
            currentSelectedButton.SetBackground(normalButtonBackground);
        clickedButton.SetBackground(selectedButtonBackground);

        selecteddBuildingDescription.text = buildingData.Description;
        selectedBuildingName.text = buildingData.buildingName;
        currentSelectedButton = clickedButton;
    }

    private void ClearContent()
    {
        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }
    }
}
