using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RankSistemi : MonoBehaviour
{

    public float puan, gereklipuan, kalanpuan, level, sonrakilevel,artipuan;
    public Text puanyazi, gereklipuanayazisi, kalanpuanyazi;
    public Image rank, sonrakirank;
    public GameObject exBar;

    public GameObject lock1;
    public GameObject lock2;
    public GameObject lock3;
    public GameObject lock4;
    public GameObject lock5;

    void Start()
    {
        level += 1;
        gereklipuan = level * 300;
        puan = PlayerPrefs.GetFloat("Puanim");
        gereklipuan = PlayerPrefs.GetFloat("GerekliPuanim");
        level = PlayerPrefs.GetFloat("Levelim");
    }

    void Update()
    {
        puanyazi.text = "" + puan;
        gereklipuanayazisi.text = "" + gereklipuan;
        kalanpuanyazi.text = "" + kalanpuan.ToString("00");

        kalanpuan = gereklipuan - puan;
        sonrakilevel = level + 1;
        exBar.transform.localScale = new Vector3 ( puan / gereklipuan, 1, 1 );
        rank.sprite = Resources.Load<Sprite>(""+level);
        sonrakirank.sprite = Resources.Load<Sprite>(""+sonrakilevel);

        PlayerPrefs.SetFloat("Puanim", puan);
        PlayerPrefs.SetFloat("GerekliPuanim", gereklipuan);
        PlayerPrefs.SetFloat("Levelim", level);

        if (puan > gereklipuan)
        {
            artipuan = puan - gereklipuan;
            puan = artipuan;
            level += 1;
            gereklipuan = level * 500;
        }
        if(level >= 5)
        {
            lock1.SetActive(false);
        }
        if (level >= 10)
        {
            lock2.SetActive(false);
        }
        if (level >= 20)
        {
            lock3.SetActive(false);
        }
        if (level >= 30)
        {
            lock4.SetActive(false);
        }
        if (level >= 50)
        {
            lock5.SetActive(false);
        }

    }
    public void puanartir()
    {
        puan += 1;
    }
    public void levelartir()
    {
        level += 1;
    }
}