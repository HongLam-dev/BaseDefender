using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ResourceHUD : MonoBehaviour
{

    [SerializeField] ItemDatabase itemDatabase;

    [SerializeField] private OnScreenResourceEntry[] resourceEntries;

    [SerializeField] private Transform player;
    [SerializeField] private Inventory playerInventory;
    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text stoneText;
    [SerializeField] private TMP_Text crystalText;
    [SerializeField] private TMP_Text soulText;

    [Serializable]
    public class OnScreenResourceEntry
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private string resourceId;
        [SerializeField] private Image icon;

        public string ResourceId => resourceId;

        public void SetAmount(string text)
        {
           label.text = text;
        }
        public void SetIcon(Sprite sprite)
        {
            icon.sprite = sprite;
        }
    }


    private void OnEnable()
    {
        ResolveInventory();
        if (playerInventory == null)
            return;

        foreach (var entry in resourceEntries)
        {
            var item = itemDatabase.GetItem(entry.ResourceId);
            if (item != null)
            {
                entry.SetIcon(item.Icon);
            }
        }

        playerInventory.OnResourcesChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (playerInventory != null)
            playerInventory.OnResourcesChanged -= Refresh;
    }

    private void ResolveInventory()
    {
        if (playerInventory == null && player != null)
            playerInventory = player.GetComponent<Inventory>();
    }

    private void Refresh()
    {
        if (playerInventory == null)
            return;

        foreach (var entry in resourceEntries)
        {
            entry.SetAmount(playerInventory.GetItemAmount(entry.ResourceId).ToString());
        }
    }

}
