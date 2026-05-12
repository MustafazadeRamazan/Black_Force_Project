using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bicaqlamaq : MonoBehaviour
{
    RaycastHit hit;
    public GameObject RayPoint;
    public CharacterController Karakter;
    Animator GunAnimset;
    public GameObject kanizi;
    public bool Canfire;
    float gunTimer;
    public float gunCooldown;
    AudioSource SesKaynak;
    public AudioClip FireSound;
    public float range;
    public float hasar;
    Dusman d;
    public AtesTusu atestus;

    void Start()
    {
        hasar = 25;
        SesKaynak = GetComponent<AudioSource>();
        GunAnimset = GetComponent<Animator>();
    }


    void Update()
    {
        if (atestus.ates && Canfire == true && Time.time > gunTimer)
        {
            Fire();
            gunTimer = Time.time + gunCooldown;
        }

    }
    void Fire()
    {
        SesKaynak.clip = FireSound;
        SesKaynak.Play();
        GunAnimset.Play("BicaqFire", -1, 0f);
        if (Physics.Raycast(RayPoint.transform.position, RayPoint.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);         
            if (hit.transform.tag == "Dusman")
            {
                Instantiate(kanizi, hit.point, Quaternion.LookRotation(hit.normal));
                d = hit.transform.gameObject.GetComponent<Dusman>();
                d.can -= hasar;
                InvokeRepeating("rank_al", 20.0f, 30.0f);
            }

        }

    }
    void rank_al()
    {
        GameObject.FindWithTag("rank").GetComponent<RankSistemi>().puanartir();
    }
}