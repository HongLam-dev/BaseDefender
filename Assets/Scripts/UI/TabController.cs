using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

class TabController:MonoBehaviour
{
    [SerializeField] private Button[] tabButtons;
    [SerializeField] private Image[] tabBackgrounds;

    [SerializeField] private Sprite normalBackground;
    [SerializeField] private Sprite selectedBackground;

    public int tabNumber => tabButtons.Count();
    public event Action<int> OnTabOpenned;
    private int oppenedTabIndex;
    private void Start()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => SelectTab(index));
        }

        SelectTab(0);
    }

    public void SelectTab(int index)
    {
        tabBackgrounds[oppenedTabIndex].sprite = normalBackground;
        tabBackgrounds[index].sprite = selectedBackground;
        oppenedTabIndex = index;
        OnTabOpenned?.Invoke(index);
    }
}
