using TMPro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BuildingUIController:MonoBehaviour
{
    [SerializeField] ConstructionManager constructionManager;
    [SerializeField] private TabController tabController;
    [SerializeField] Transform contentContainer;

    [SerializeField] TMP_Text categoryTitle;

    [SerializeField] Transform buidingDescriptionTab;
    [SerializeField] Button buildButton;
    [SerializeField] TMP_Text selectedBuildingName;
    [SerializeField] TMP_Text selecteddBuildingDescription;
    [SerializeField] private TMP_Text selectedMaterialDetailsText;
    [SerializeField] private ScrollRect requiredMaterialsScroll;
    [SerializeField] private RectTransform requiredMaterialsContent;
    [SerializeField] private MaterialEntryView materialEntryPrefab;
    private readonly List<ItemStack> displayedResourceCosts = new();
    private readonly List<MaterialEntryView> materialEntryViews = new();
    private string selectedResourceId;

    [SerializeField] BuildingButton buildingButtonPrefab;
    [SerializeField] Sprite normalButtonBackground;
    [SerializeField] Sprite selectedButtonBackground;
    [SerializeField] BuildingDatabase buildingDatabase;

    [SerializeField] Transform buildingSelectionTab;
    [SerializeField] Transform buildingConfirmTab;

    [SerializeField] Button confirmBuildButton;
    [SerializeField] Button cancelBuildButton;

    private BuildingButton currentSelectedButton;
    private BuildingData selectedBuildingData;

    private void Start()
    {
        tabController.OnTabOpenned += HandleTabOpened;
        buildButton.onClick.AddListener(Build);
        confirmBuildButton.onClick.AddListener(Confirm);
        cancelBuildButton.onClick.AddListener(Cancel);
        tabController.SelectTab(0);
    }

    private void OnEnable()
    {
        buildingConfirmTab.gameObject.SetActive(false);
        buildingSelectionTab.gameObject.SetActive(true);

        if (constructionManager != null && constructionManager.PlayerInventory != null)
            constructionManager.PlayerInventory.OnResourcesChanged += RefreshSelectedBuilding;

        RefreshSelectedBuilding();
    }

    private void OnDisable()
    {
        if (constructionManager != null && constructionManager.PlayerInventory != null)
            constructionManager.PlayerInventory.OnResourcesChanged -= RefreshSelectedBuilding;
    }

    private void OnDestroy()
    {
        if (tabController != null)
            tabController.OnTabOpenned -= HandleTabOpened;
    }

    private void Build()
    {
        if (selectedBuildingData == null || !constructionManager.SelectBuilding(selectedBuildingData))
            return;

        buildingConfirmTab.gameObject.SetActive(true);
        buildingSelectionTab.gameObject.SetActive(false);
    }

    private void Confirm()
    {
        if (constructionManager.ConfirmPlacement())
            Close();
        else
            RefreshSelectedBuilding();
    }

    private void Cancel()
    {
        constructionManager.CancelPlacement();
        Close();
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }
    private void LoadBuildingCategory(BuildingCategory buildingCategory)
    {
        ClearContent();
        buidingDescriptionTab.gameObject.SetActive(false);
        currentSelectedButton = null;
        selectedBuildingData = null;
        RefreshSelectedBuilding();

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

        selectedBuildingName.text = buildingData.buildingName;
        currentSelectedButton = clickedButton;
        selectedBuildingData = buildingData;
        selectedResourceId = null;
        RefreshSelectedBuilding();
    }

    private void HandleTabOpened(int index)
    {
        LoadBuildingCategory((BuildingCategory)index);
    }

    private void RefreshSelectedBuilding()
    {
        if (selectedBuildingData == null)
        {
            buildButton.interactable = false;
            selectedResourceId = null;
            RebuildMaterialEntries();
            return;
        }

        selecteddBuildingDescription.text = selectedBuildingData.Description;
        buildButton.interactable = constructionManager != null &&
                                   constructionManager.CanAfford(selectedBuildingData);

        RebuildMaterialEntries();
    }

    private void RebuildMaterialEntries()
    {
        if (requiredMaterialsContent == null || requiredMaterialsScroll == null ||
            selectedMaterialDetailsText == null)
            return;

        displayedResourceCosts.Clear();
        materialEntryViews.Clear();
        foreach (Transform child in requiredMaterialsContent)
            Destroy(child.gameObject);

        if (selectedBuildingData != null && selectedBuildingData.requiredResources != null)
        {
            Dictionary<string, int> indexByItemId = new();
            foreach (ItemStack required in selectedBuildingData.requiredResources)
            {
                if (required == null || required.item == null ||
                    string.IsNullOrEmpty(required.item.id) || required.amount <= 0)
                    continue;

                if (indexByItemId.TryGetValue(required.item.id, out int index))
                    displayedResourceCosts[index].amount += required.amount;
                else
                {
                    indexByItemId.Add(required.item.id, displayedResourceCosts.Count);
                    displayedResourceCosts.Add(new ItemStack
                    {
                        item = required.item,
                        amount = required.amount
                    });
                }
            }
        }

        foreach (ItemStack cost in displayedResourceCosts)
            CreateMaterialEntry(cost);

        requiredMaterialsScroll.horizontalNormalizedPosition = 0f;
        if (displayedResourceCosts.Count == 0)
        {
            selectedResourceId = null;
            selectedMaterialDetailsText.text = selectedBuildingData == null
                ? string.Empty
                : "No materials required";
        }
        else if (string.IsNullOrEmpty(selectedResourceId))
            selectedMaterialDetailsText.text = "Tap a material to see its name";

        RefreshMaterialEntryValues();
    }

    private void CreateMaterialEntry(ItemStack cost)
    {
        Inventory inventory = constructionManager != null ? constructionManager.PlayerInventory : null;
        MaterialEntryView view = Instantiate(materialEntryPrefab, requiredMaterialsContent);
        view.gameObject.name = "Material_" + cost.item.id;
        int ownedAmount = inventory != null ? inventory.GetItemAmount(cost.item.id) : 0;
        view.Bind(cost, ownedAmount, SelectMaterial);
        materialEntryViews.Add(view);
    }

    private void RefreshMaterialEntryValues()
    {
        Inventory inventory = constructionManager != null ? constructionManager.PlayerInventory : null;
        foreach (MaterialEntryView view in materialEntryViews)
        {
            int ownedAmount = inventory != null ? inventory.GetItemAmount(view.Cost.item.id) : 0;
            view.SetAmounts(ownedAmount);

            if (view.Cost.item.id == selectedResourceId)
                ShowMaterialDetails(view.Cost, ownedAmount, ownedAmount >= view.Cost.amount);
        }
    }

    private void SelectMaterial(MaterialEntryView view)
    {
        selectedResourceId = view.Cost.item.id;
        Inventory inventory = constructionManager != null ? constructionManager.PlayerInventory : null;
        int ownedAmount = inventory != null
            ? inventory.GetItemAmount(view.Cost.item.id)
            : 0;
        ShowMaterialDetails(view.Cost, ownedAmount, ownedAmount >= view.Cost.amount);
    }

    private void ShowMaterialDetails(ItemStack cost, int ownedAmount, bool hasEnough)
    {
        selectedMaterialDetailsText.text = cost.item.itemName + "  " + ownedAmount + " / " + cost.amount;
        selectedMaterialDetailsText.color = hasEnough
            ? new Color(0.55f, 0.95f, 0.65f)
            : new Color(1f, 0.48f, 0.48f);
    }

    private void ClearContent()
    {
        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }
    }
}
