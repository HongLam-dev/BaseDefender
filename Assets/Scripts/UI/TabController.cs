using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

class TabController:MonoBehaviour
{
    [SerializeField] private Button[] tabButtons;

    [Header("Optional Tabs")]
    [SerializeField] bool useTabs=false;
    [SerializeField] private Transform[] correspondTabs;

    [Header("Button Background")]
    [SerializeField] private Image[] tabBackgrounds;
    [SerializeField] private Sprite normalBackground;
    [SerializeField] private Sprite selectedBackground;

    public int tabNumber => tabButtons.Count();
    public event Action<int> OnTabOpenned;
    private int oppenedTabIndex=0;
    private void Start()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => SelectTab(index));
        }

    }

    public void SelectTab(int index)
    {
        CloseCurrentTab();
        if(useTabs)
        {
            correspondTabs[index].gameObject.SetActive(true);
        }

        tabBackgrounds[index].sprite = selectedBackground;
        oppenedTabIndex = index;
        OnTabOpenned?.Invoke(index);
    }

    public void CloseCurrentTab()
    {
        tabBackgrounds[oppenedTabIndex].sprite = normalBackground;
        if (useTabs)
        {
            correspondTabs[oppenedTabIndex].gameObject.SetActive(false);
        }
    }
}
