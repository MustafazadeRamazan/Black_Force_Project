using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Dusman : MonoBehaviour
{
    Animator dusman;
    NavMeshAgent Agent;
    public float mermi, shottime, firerate, zaman, can;
    public bool ates,yurume,reload;
    public ParticleSystem muzzleflash;
    public GameObject oluSoldier;
    AudioSource SesKaynak;
    public GameObject kanizi;
    public AudioClip FireSound;
    RaycastHit hit;
    public GameObject RayPoint;
    public float range;
    Transform spawndusman;
    public GameObject dusman1;
    Vector3 poz;
    void Start()
    {
        can = 100;
        dusman = GetComponent<Animator>();
        Agent = GetComponent<NavMeshAgent>();
        SesKaynak = GetComponent<AudioSource>();
        spawndusman = GameObject.FindGameObjectWithTag("dusmanspawn").transform;
    }
    void Update()
    {
        poz = new Vector3(GameObject.FindWithTag("esger").transform.position.x, transform.position.y, GameObject.FindWithTag("esger").transform.position.z);
        float mesafe = Vector3.Distance(transform.position, GameObject.FindWithTag("esger").transform.position);

        if (mesafe < 100 && mesafe > 10)
        {
            Agent.enabled = true;
            Agent.destination = GameObject.FindWithTag("esger").transform.position;
            ates = false;
            yurume = true;
            reload = false;
            CancelInvoke("canini_al");
        }
        if (mesafe < 10)
        {
            ates = true;
            yurume = false;
            reload = false;
        }
        if (mermi <= 0)
        {
            ates = false;
            reload = true;
            CancelInvoke("canini_al");
        }
        if (ates)
        {
            if (Physics.Raycast(RayPoint.transform.position, RayPoint.transform.forward, out hit, range))
            {
                dusman.Play("SoldierFire");
                transform.LookAt(poz);
                Agent.enabled = true;
                Agent.destination = GameObject.FindWithTag("esger").transform.position;
                if (mermi > 0 && shottime <= Time.time)
                {
                    InvokeRepeating("canini_al",2.0f,7.0f);
                    shottime = Time.time + firerate;
                    muzzleflash.Play();
                    SesKaynak.clip = FireSound;
                    SesKaynak.Play();
                    mermi--;
                    if (hit.transform.tag == "esger")
                    {
                        Instantiate(kanizi, hit.point, Quaternion.LookRotation(hit.normal));
                    }
                }
            }
        }
        if (yurume)
        {
            Agent.enabled = true;
            Agent.destination = GameObject.FindWithTag("esger").transform.position;
            dusman.Play("SoldierRun");
            muzzleflash.Stop();
            reload = false;
        }
        if (reload)
        {
            Agent.enabled = true;
            Agent.destination = GameObject.FindWithTag("esger").transform.position;
            dusman.Play("Reloading");
            muzzleflash.Stop();
            zaman -= Time.deltaTime;
            yurume = false;
            if (zaman < 0)
            {
                mermi = 30;
                zaman = 3f;
            }
        }
        if (can <= 0)
        {          
            Instantiate(oluSoldier,transform.position, transform.rotation);
            Destroy(gameObject);
            GameObject askerler = Instantiate(dusman1, spawndusman.transform.position, spawndusman.transform.rotation) as GameObject;
            askerler.GetComponent<Dusman>().enabled = true;
            askerler.GetComponent<Animator>().enabled = true;
            askerler.GetComponent<NavMeshAgent>().enabled = true;
            askerler.GetComponent<AudioSource>().enabled = true;
        }
    }
    void canini_al()
    {
        GameObject.FindWithTag("esger").GetComponent<GameController>().can_azalt();
    }
}