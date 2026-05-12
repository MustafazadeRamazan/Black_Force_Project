using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class time : MonoBehaviour
{
    public int minutes;
    public int sec;

    int totalSeconds = 0;
    int Total_SECONDS = 0;

    void Start()
    {
        StartCoroutine("second");
        if (minutes > 0)
            totalSeconds += minutes * 60;
        if (sec > 0)
            totalSeconds += sec;

        Total_SECONDS = totalSeconds;
    }
    void Update()
    {
        if (sec == 0 && minutes == 0)
        {
            SceneManager.LoadScene("Menu");
            StopCoroutine("second");   
        }
    }
    IEnumerator second()
    {
        yield return new WaitForSeconds(1f);
        if (sec > 0)
            sec--;
        if (sec == 0 && minutes != 0)
        {
            sec = 60;
            minutes--;
        }
        fillloading();
        StartCoroutine(second());
    }
    void fillloading()
    {
        totalSeconds--;
        float fill = (float)totalSeconds / Total_SECONDS;
    }
}