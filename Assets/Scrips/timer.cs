using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class timer : MonoBehaviour
{
    public Text timeText;
    public int minutes;
    public int sec;
    public GameObject Gameover;
    public GameObject gulle;
    public GameObject chroshair;
    public GameObject canvesaat;
    public GameObject silahpanel;
    public GameObject silah2panel;
    public GameObject bicakpanel;
    public GameObject fpsadam;
    public GameObject deadcamera;
    public GameObject ayarlar;
    public GameObject timeup;
    public GameObject canvasdakilar;

    int totalSeconds = 0;
    int Total_SECONDS = 0;

    void Start()
    {
        timeText.text = minutes + ":" + sec;
        if (minutes > 0)
            totalSeconds += minutes * 60;
        if (sec > 0)
            totalSeconds += sec;

        Total_SECONDS = totalSeconds;
        StartCoroutine(second());
    }

    void Update()
    {
        if (sec == 0 && minutes == 0)
        {
            fpsadam.SetActive(false);
            deadcamera.SetActive(true);
            Gameover.SetActive(true);
            timeup.SetActive(true);
            gulle.SetActive(false);
            chroshair.SetActive(false);
            canvesaat.SetActive(false);
            silahpanel.SetActive(false);
            silah2panel.SetActive(false);
            bicakpanel.SetActive(false);
            ayarlar.SetActive(false);
            canvasdakilar.SetActive(false);
            StopCoroutine(second());
        }

    }
    IEnumerator second()
    {
        yield return new WaitForSeconds(1f);
        if (sec > 0)
            sec--;
        if(sec == 0 && minutes != 0)
        {
            sec = 60;
            minutes--;
        }
        timeText.text = minutes + ":" + sec;
        fillloading();
        StartCoroutine(second());
    }
    void fillloading()
    {
        totalSeconds--;
        float fill = (float)totalSeconds/Total_SECONDS;
    }
 }