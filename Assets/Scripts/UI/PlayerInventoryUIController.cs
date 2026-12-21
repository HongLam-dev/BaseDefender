using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System;
public class PlayerInventoryUIController : MonoBehaviour
{

    [SerializeField] Inventory playerInventory;
    [SerializeField] private Transform itemSlotContainer;
    [SerializeField] private ItemSlot itemSlotPrefab;
    [SerializeField] int maxItemSlot=16;
    [Header("Rarity Settings")]
    [SerializeField] private Color commonColor;
    [SerializeField] private Color uncommonColor;
    [SerializeField] private Color rareColor;
    [SerializeField] private Color epicColor;
    [SerializeField] private Color legendaryColor;

    [SerializeField] private Sprite commonBanner;
    [SerializeField] private Sprite uncommonBanner;
    [SerializeField] private Sprite rareBanner;
    [SerializeField] private Sprite epicBanner;
    [SerializeField] private Sprite legendaryBanner;
    [Header("Selected Item")]
    [SerializeField] private Transform selectedItemPanel;
    [SerializeField] private TMP_Text itemNameTxt;
    [SerializeField] private TMP_Text descriptionTxt;
    [SerializeField] private Image rarityBanner;
    [SerializeField] private Sprite normalSlotBackground;
    [SerializeField] private Sprite selectedSlotBackground;
    [SerializeField] private TMP_Text statText;

    [Header("Capacity")]
    [SerializeField] Image capacityFill;
    [SerializeField] TMP_Text capacityText;
    [Header("Actions")]
    [SerializeField] private Button equipButton;
    [SerializeField] private Button unequipButton;

    private List<ItemSlot> itemSlots=new();
    private int selectedSlot=-1;
    private void Awake()
    {
        foreach (Transform child in itemSlotContainer)
        {
            Destroy(child.gameObject);
        }
        for (int i=0;i<maxItemSlot;i++)
        {
            int slotIndex = i;
            GameObject itemSlotObj = Instantiate(itemSlotPrefab.gameObject, itemSlotContainer);
            ItemSlot itemSlot = itemSlotObj.GetComponent<ItemSlot>();
            itemSlot.Clear();
            itemSlot.OnClick += itemData=> SelectItem(itemData, slotIndex,false);
            itemSlots.Add(itemSlot);
        }
    }

    private void OnEnable()
    {
        playerInventory.OnResourceAdded += Refresh;
        Refresh(null);
    }

    private void OnDisable()
    {
        playerInventory.OnResourceAdded -= Refresh;
        equipButton.onClick.RemoveListener(EquipSelectedItem);
    }

    public void SelectItem(ItemData item,int id,bool isEquipmentSlot)
    {
        if (item == null)
        {
            return;
        }

        if(selectedSlot!=-1)
        {
            itemSlots[selectedSlot].SetBackground(normalSlotBackground);
        }
        itemSlots[id].SetBackground(selectedSlotBackground);
        selectedSlot = id;
        selectedItemPanel.gameObject.SetActive(true);
        itemNameTxt.text = item.itemName;
        descriptionTxt.text = item.description;
        rarityBanner.sprite = GetRarityBanner(item.rarity);
        RefreshStats(item);

        if(isEquipmentSlot)
        {
            equipButton.gameObject.SetActive(false);
            unequipButton.gameObject.SetActive(true);
        } 
        else
        {
            RefreshEquipButton(item);
        }

    }

    private void RefreshStats(ItemData item)
    {
        statText.text = "";
       for(int i=0; i<item.stats.Count();i++)
        {
            statText.text += GetStatText(item.stats[i].statType);
            if(i!=item.stats.Count()-1)
                statText.text += ", ";
        }
    }

    private void RefreshEquipButton(ItemData item)
    {
        equipButton.gameObject.SetActive(item.canBeEquipped);
        equipButton.interactable = item.canBeEquipped;
    }

    private void EquipSelectedItem()
    {
        
    }

    private Color GetRarityColor(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Common => commonColor,
            Rarity.Uncommon => uncommonColor,
            Rarity.Rare => rareColor,
            Rarity.Epic => epicColor,
            Rarity.Legendary => legendaryColor,
            _ => Color.white
        };
    }

    private Sprite GetRarityBanner(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Common => commonBanner,
            Rarity.Uncommon => uncommonBanner,
            Rarity.Rare => rareBanner,
            Rarity.Epic => epicBanner,
            Rarity.Legendary => legendaryBanner,
            _ => null
        };
    }

    private string GetStatText(StatType statType)
    {
        return statType switch
        {
            StatType.MaxHealth => "HP",
            StatType.AttackDamage=>"Atk",
            StatType.AttackSpeed => "ASpd",
            StatType.CriticalChance => "Crit Rate",
            StatType.Defense => "Def",
            StatType.MovementSpeed => "Spd",
            _=> "Unknown stat"
        };
    }

    private void Refresh(ItemStack addedStack)
    {
        selectedItemPanel.gameObject.SetActive(false);
        for (int i = 0; i < playerInventory.AllItems.Count(); i++)
        {
            if (i < maxItemSlot)
            {
                ItemStack itemStack = playerInventory.AllItems[i];
                itemSlots[i].SetItem(itemStack.item, itemStack.amount, GetRarityColor(itemStack.item.rarity));
            }
            else
                break;
        }
        capacityFill.fillAmount =(float) playerInventory.UsedCapacity/ playerInventory.MaxCapacity;
        capacityText.text = playerInventory.UsedCapacity +"/"+ playerInventory.MaxCapacity;
    }

}