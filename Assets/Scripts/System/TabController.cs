using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImanges;
    public GameObject[] pages;
    void Start()
    {
        ActivateTab(0);
    }

    public void ActivateTab(int tabNo) 
    {
        for (int i = 0; i < pages.Length; i++) 
        {
            pages[i].SetActive(false);
            tabImanges[i].color = Color.gray;
        }
        pages[tabNo].SetActive(true);
        tabImanges[tabNo].color = Color.white;
    }
}
