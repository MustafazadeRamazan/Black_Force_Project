using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OyunAyarlari : MonoBehaviour
{
    public bool market;
    public GameObject marketPanel;
    public GameObject ayarlar;
    public GameObject chroshair;
    public GameObject HealtyBar;
    void Start()
    {
        market = true;
        ayarlar.SetActive(false);
        chroshair.SetActive(false);
        HealtyBar.SetActive(false);
    }
    void Update()
    {
        if (market)
        {
            marketPanel.SetActive(true);
        }
        else
        {
            marketPanel.SetActive(false);
        }

    }
    public void shop()
    {
        market = true;
        ayarlar.SetActive(false);
        chroshair.SetActive(false);
        HealtyBar.SetActive(false);
    }
    public void shop2menu()
    {
        market = false;
        chroshair.SetActive(true);
        HealtyBar.SetActive(true);
    }

}