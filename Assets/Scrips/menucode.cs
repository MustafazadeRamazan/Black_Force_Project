using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class menucode : MonoBehaviour {

    [Header("UIPAGES")]
    public GameObject settingsScreen;
    public GameObject creditsScreen;
    public GameObject mainScreen;
    public GameObject ProfileScreen;
    public GameObject MarketScreen;
    public GameObject [] profilsekiller;
    public InputField TextBox;
    public string profilismi;
    public Market m;
    public Text paraYazi;
    public Text paraYazi2;

    void Start()
    {
        profilismi = PlayerPrefs.GetString("profilimiz");
        profilacma(profilismi);
    }

    void Update()
    {
        paraYazi.text = m.para.ToString("");
        paraYazi2.text = m.para.ToString("");
        PlayerPrefs.SetString("profilimiz", profilismi);
    }
    public void profilacma(string isim)
    {
        for (int i = 0; i < profilsekiller.Length; i++)
        {
            profilsekiller[i].SetActive(false);
        }
        switch (isim)
        {
            case "none0":
                profilsekiller[0].SetActive(true);
                profilismi = isim;
                break;
            case "none1":
                profilsekiller[1].SetActive(true);
                profilismi = isim;
                break;
            case "none2":
                profilsekiller[2].SetActive(true);
                profilismi = isim;
                break;
            case "none3":
                profilsekiller[3].SetActive(true);
                profilismi = isim;
                break;
            case "none4":
                profilsekiller[4].SetActive(true);
                profilismi = isim;
                break;
            case "none5":
                profilsekiller[5].SetActive(true);
                profilismi = isim;
                break;
        }
    }
    public void Settings()
    {
        mainScreen.SetActive(false);
        settingsScreen.SetActive(true);
    }

    public void set2Menu()
    {
        mainScreen.SetActive(true);
        settingsScreen.SetActive(false);
    }

    public void Credits()
    {
        mainScreen.SetActive(false);
        creditsScreen.SetActive(true);
    }
    
    public void cre2Menu()
    {
        mainScreen.SetActive(true);
        creditsScreen.SetActive(false);
    }
    public void profile()
    {
        ProfileScreen.SetActive(true);
    }
    public void profile2()
    {
        ProfileScreen.SetActive(false);
    }
    public void market()
    {
        MarketScreen.SetActive(true);
    }
    public void market2menu()
    {
        MarketScreen.SetActive(false);
    }
    public void clickSaveButton()
    {
        PlayerPrefs.SetString("name", TextBox.text);
    }

    public void Exit()
    {
        Application.Quit();
    }
    public void youtube()
    {
        Application.OpenURL("");
    }
    public void instagram()
    {
        Application.OpenURL("");
    }
    public void discord()
    {
        Application.OpenURL("");
    }
    public void rate()
    {
        Application.OpenURL("");
    }
    public void sendfeedback()
    {
        Application.OpenURL("");
    }
    public void reloadPage()
    {
        SceneManager.LoadScene("Menu");
    }
}
