using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class FloatingTextManager : MonoBehaviour
{
    [SerializeField] Transform container;
    [SerializeField] int maxPoolSize=20;
    [SerializeField] GameObject floatingTextPrefab;

    [SerializeField] Transform player;
    [SerializeField] Inventory playerInventory;

    [SerializeField] Vector3 floatingTextStartPositionOffset = new Vector3(0,1,0);

    int currentIndex=0;
    List<FloatingText> pool = new();

    private void Start()
    {
        playerInventory = player.GetComponent<Inventory>();
        playerInventory.OnResourceAdded += HandleResourceAdded;
    }

    private void HandleResourceAdded(ItemStack stack)
    {
        GetText().Initialize(player.transform.position + floatingTextStartPositionOffset, stack.amount.ToString(),Color.green, stack.item.icon);
    }

    FloatingText GetText()
    {
        if (pool.Count < maxPoolSize)
        {
            GameObject obj = Instantiate(floatingTextPrefab, container);
            FloatingText text = obj.GetComponent<FloatingText>();
            pool.Add(text);
        }

        if (currentIndex >= pool.Count)
            currentIndex = 0;

        return pool[currentIndex++];
    }

    public void InitializeHealthText(Vector3 position, int value,bool isEnemy)
    {
        Color color;
        string text;
        if (value > 0)
        {
            color = Color.green;
            text = "+" + value.ToString();
        }
        else
        {
            if(isEnemy)
            {
                color = Color.gray;
                text = value.ToString();
            }
            else
            {
                color = Color.red;
                text = value.ToString();
            }
        }
        GetText().Initialize(position + floatingTextStartPositionOffset,text,color);
    }

}
