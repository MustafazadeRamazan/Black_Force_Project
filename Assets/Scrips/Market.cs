using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Market : MonoBehaviour
{
    public GameObject Ppanel;
    public GameObject Sgpanel;
    public GameObject Rpanel;
    public GameObject Shpanel;
    public GameObject Snipanel;
    public float para;
    public string[] silahlar;
    public float[] fiyatlar;
    public SilahOlaylari sr;
    public Text paraYazi;
    void Start()
    {
        para = PlayerPrefs.GetFloat("Paramiz");
    }
    void Update()
    {
        paraYazi.text = para.ToString("");
    }
    public void SatinAl(string isim)
    {
        for (int i = 0; i < silahlar.Length; i++)
        {
            if (silahlar[i] == isim)
            {
                if (para >= fiyatlar[i])
                {
                    para -= fiyatlar[i];
                    PlayerPrefs.SetFloat("Paramiz", para);
                    sr.silahismi = silahlar[i];
                    sr.silahacma(sr.silahismi);
                }

            }

        }

    }
    public void PistolPanel()
    {
        Ppanel.SetActive(true);
        Sgpanel.SetActive(false);
        Rpanel.SetActive(false);
        Shpanel.SetActive(false);
        Snipanel.SetActive(false);
    }
    public void SubMachinePanel()
    {
        Ppanel.SetActive(false);
        Sgpanel.SetActive(true);
        Rpanel.SetActive(false);
        Shpanel.SetActive(false);
        Snipanel.SetActive(false);
    }
    public void RiflePanel()
    {
        Ppanel.SetActive(false);
        Sgpanel.SetActive(false);
        Rpanel.SetActive(true);
        Shpanel.SetActive(false);
        Snipanel.SetActive(false);
    }
    public void ShotgunPanel()
    {
        Ppanel.SetActive(false);
        Sgpanel.SetActive(false);
        Rpanel.SetActive(false);
        Shpanel.SetActive(true);
        Snipanel.SetActive(false);
    }
    public void SniperPanel()
    {
        Ppanel.SetActive(false);
        Sgpanel.SetActive(false);
        Rpanel.SetActive(false);
        Shpanel.SetActive(false);
        Snipanel.SetActive(true);
    }
    public void para_artir()
    {
        para += 1;
        PlayerPrefs.SetFloat("Paramiz", para);
    }
    public void OduluAl()
    {
        para += 300;
        PlayerPrefs.SetFloat("Paramiz", para);
    }
}
          