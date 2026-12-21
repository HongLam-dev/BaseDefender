using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image glow;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text amountTxt;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text weightTxt;
    ItemData data;
    public Action<ItemData> OnClick;


    private void Start()
    {
        button.onClick.AddListener(() => OnClick?.Invoke(data));
    }

    public void SetItem(ItemData data, int amount, Color rarityColor)
    {
        this.data = data;
        icon.sprite = data.icon;
        icon.enabled = data.icon != null;

        amountTxt.text = amount.ToString();
        amountTxt.gameObject.SetActive(amount > 1);

        glow.color = rarityColor;
        glow.enabled = true;
        weightTxt.transform.parent.gameObject.SetActive(true);
        weightTxt.text = (amount * data.weight).ToString();
    }

    public void SetBackground(Sprite backgroundSprite)
    {
        background.sprite = backgroundSprite;
    }

    public void Clear()
    {
        this.data = null;
        icon.sprite = null;
        icon.enabled = false;
        weightTxt.transform.parent.gameObject.SetActive(false);
        amountTxt.text = "";
        amountTxt.gameObject.SetActive(false);
        glow.enabled = false;
    }

    public ItemData GetItemData()
    {
        return data;
    }
}