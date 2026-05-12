using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ilkgiris : MonoBehaviour
{
    AudioSource SesKaynak;
    public AudioClip CashSound;
    public GameObject panel;
    public Market m;
    public int ilk = 0;

    void Start()
    {
        SesKaynak = GetComponent<AudioSource>();
        ilk = PlayerPrefs.GetInt("ilk");
        if (ilk == 1)
        {
            panel.SetActive(false);
        }
    }

    public void pul()
    {
        SesKaynak.clip = CashSound;
        SesKaynak.Play();
        m.para += 3000;
        PlayerPrefs.SetFloat("Paramiz", m.para);
        ilk = 1;
        panel.SetActive(false);
        PlayerPrefs.SetInt("ilk", ilk);
    }
}
