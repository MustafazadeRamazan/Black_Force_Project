using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Helicopter : MonoBehaviour
{
    public float can;
    public GameObject heliadam;
    public GameObject timeup;
    public GameObject gulle;
    public GameObject chroshair;
    public GameObject canvesaat;
    public GameObject silahpanel;
    public GameObject silah2panel;
    public GameObject bicakpanel;
    public GameObject ayarlar;
    public GameObject winpanel;
    public GameObject fpsadam;
    public GameObject deadcamera;
    public GameObject canvasdakilar;
    public GameObject skop;
    public GameObject hud;
    public Text helicantext;

    void Start()
    {
        can = 2000;
    }
    void Update()
    {
        helicantext.text = can.ToString() + "%";
        if (can <= 0)
        {
            heliadam.SetActive(false);
            timeup.SetActive(false);
            hud.SetActive(false);
            gulle.SetActive(false);
            chroshair.SetActive(false);
            canvesaat.SetActive(false);
            silahpanel.SetActive(false);
            silah2panel.SetActive(false);
            bicakpanel.SetActive(false);
            ayarlar.SetActive(false);
            winpanel.SetActive(true);
            fpsadam.SetActive(false);
            canvasdakilar.SetActive(false);
            skop.SetActive(false);
            deadcamera.SetActive(true);
        }
    }

}