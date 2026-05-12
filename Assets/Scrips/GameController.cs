using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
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
    public GameObject wtext;
    public GameObject hud;
    public GameObject Canvasdakilar;
    public GameObject skop;
    public GameObject mpanel;
    RaycastHit Takehit;
    AudioSource SesKaynak;
    public AudioClip TakeSound;
    public GameObject MainRayPoint;
    public float takerange,can;
    public float maxcan = 100;
    public Text cantext;
    public TakeTus takebtn;
    public GameObject take;

    void Start()
    {
        can = 100;
        SesKaynak = GetComponent<AudioSource>();
    }
    void Update() {
        if(can <= 30)
        {
            hud.SetActive(true);
        }
        else
        {
            hud.SetActive(false);
        }
        if (can <= 0)
        {
            fpsadam.SetActive(false);
            deadcamera.SetActive(true);
            Gameover.SetActive(true);
            gulle.SetActive(false);
            chroshair.SetActive(false);
            canvesaat.SetActive(false);
            mpanel.SetActive(false);
            silahpanel.SetActive(false);
            silah2panel.SetActive(false);
            bicakpanel.SetActive(false);
            ayarlar.SetActive(false);
            skop.SetActive(false);
            wtext.SetActive(false);
            Canvasdakilar.SetActive(false);
        }
        cantext.text = can.ToString();
        if (can > maxcan)
        {
           can = maxcan;
        }
        if (Physics.Raycast(MainRayPoint.transform.position, MainRayPoint.transform.forward, out Takehit, takerange))
        {
            if (Takehit.collider.gameObject.tag == "candolduran")
            {
                take.SetActive(true);
                if (takebtn.taketus)
                {
                    SesKaynak.clip = TakeSound;
                    SesKaynak.Play();
                    can += 100;
                    Destroy(Takehit.collider.gameObject);
                }
            }
            if (Takehit.transform.tag == "Untagged")
            {
                take.SetActive(false);
            }
        }
    }
    public void can_azalt()
    {
        can -= 1;
    }
}
