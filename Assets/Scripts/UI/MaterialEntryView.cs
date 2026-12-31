using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MaterialEntryView : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amountText;

    public ItemStack Cost { get; private set; }

    public void Bind(ItemStack cost, int ownedAmount, Action<MaterialEntryView> onSelected)
    {
        Cost = cost;
        icon.sprite = cost.item.icon;
        icon.preserveAspect = true;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelected?.Invoke(this));
        SetAmounts(ownedAmount);
    }

    public void SetAmounts(int ownedAmount)
    {
        bool hasEnough = ownedAmount >= Cost.amount;
        amountText.text = ownedAmount + "/" + Cost.amount;
        amountText.color = hasEnough
            ? new Color(0.55f, 0.95f, 0.65f)
            : new Color(1f, 0.48f, 0.48f);
        background.color = hasEnough
            ? new Color(0.12f, 0.3f, 0.18f, 0.9f)
            : new Color(0.32f, 0.12f, 0.13f, 0.9f);
    }
}
