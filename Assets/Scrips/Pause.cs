using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public GameObject OptionsMenu;
    public GameObject pauseMenu;
    public GameObject HealtyBar;
    public GameObject setbutton;

    public void Settings()
    {
        pauseMenu.SetActive(false);
        OptionsMenu.SetActive(true);
        HealtyBar.SetActive(false);
        setbutton.SetActive(false);
    }
    public void set2Menu()
    {
        pauseMenu.SetActive(true);
        OptionsMenu.SetActive(false);
        HealtyBar.SetActive(true);
        setbutton.SetActive(false);
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        HealtyBar.SetActive(true);
        setbutton.SetActive(true);
        Time.timeScale = 1f;
    }

    public void Pauze()
    {
        pauseMenu.SetActive(true);
        setbutton.SetActive(false);
        Time.timeScale = 0f;
    }

}