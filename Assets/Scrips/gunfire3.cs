using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class gunfire3 : MonoBehaviour
{

    public float reloadcooldown;
    public float AmmoInGun;
    public float AmmoInPocket;
    public float AmmoMax;
    float AddableAmmo;
    public Text AmmoCounter;
    public Text PocketAmmoCounter;
    float reloadtimer;
    public float hasar;
    Dusman d;

    public GameObject impactEffect;
    public GameObject kanizi;
    RaycastHit hit;
    RaycastHit Takehit;
    public GameObject RayPoint;
    public GameObject MainRayPoint;
    public CharacterController Karakter;
    public GameObject skop;
    public GameObject skop1;
    public GameObject skop2;
    Animator GunAnimset;
    public AtesTusu atestus;
    public bool Canfire;
    public ReloadTusu reloadtus;
    float gunTimer;
    public float gunCooldown;
    public ParticleSystem MuzzleFlash;

    AudioSource SesKaynak;
    public AudioClip FireSound;
    public AudioClip TakeSound;
    Helicopter h;
    public float range;
    public float takerange;
    public AudioClip ReloadSound;
    public TakeTus takebtn;
    public Animator animator;
    public GameObject weaponCamera;
    public Camera mainCamera;
    public GameObject ChrosHair;
    public GameObject marketbtn;
    public AudioClip ScopeSound;
    public GameObject down;
    public float scopeFOV = 10f;
    private float normalFOV;
    public GameObject take;
    public GameObject silahimiatma;
    public GameObject reloadim;
    public GameObject p1;
    public GameObject p2;
    public GameObject p3;
    public GameObject ScopeOverlay;
    private bool isScoped = false;
    public Button skof;


    void Start()
    {
        hasar = 100;
        SesKaynak = GetComponent<AudioSource>();
        GunAnimset = GetComponent<Animator>();
    }


    void Update()
    {
        skop.SetActive(true);
        skop1.SetActive(false);
        skop2.SetActive(false);
        GunAnimset.SetFloat("hiz", Karakter.velocity.magnitude);

        if (Physics.Raycast(MainRayPoint.transform.position, MainRayPoint.transform.forward, out Takehit, takerange))
        {
            if (Takehit.collider.gameObject.tag == "ammo")
            {
                take.SetActive(true);
                if (takebtn.taketus)
                {
                    CancelInvoke("para_al");
                    SesKaynak.clip = TakeSound;
                    SesKaynak.Play();
                    AmmoInPocket = AmmoInPocket + 10;
                    Destroy(Takehit.collider.gameObject);
                }
            }
            if (Takehit.collider.gameObject.tag == "Untagged")
            {
                take.SetActive(false);
            }
        }


        AmmoCounter.text = AmmoInGun.ToString();
        PocketAmmoCounter.text = AmmoInPocket.ToString();

        AddableAmmo = AmmoMax - AmmoInGun;

        if (AddableAmmo > AmmoInPocket)
        {
            AddableAmmo = AmmoInPocket;
        }
        if (reloadtus.reload && AddableAmmo > 0 && AmmoInPocket > 0)
        {
            if (Time.time > reloadtimer)
            {
                StartCoroutine(Reload());
                CancelInvoke("para_al");
                reloadtimer = Time.time + reloadcooldown;
            }
        }
        if (atestus.ates && Canfire == true && Time.time > gunTimer && AmmoInGun > 0)
        {
            Fire();
            gunTimer = Time.time + gunCooldown;
        }

    }
    void Fire()
    {
        MuzzleFlash.Play();
        GunAnimset.Play("Awpfire", -1, 0f);
        SesKaynak.clip = FireSound;
        SesKaynak.Play();
        AmmoInGun--;
        if (Physics.Raycast(RayPoint.transform.position, RayPoint.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);
            Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            if (hit.transform.tag == "Dusman")
            {
                Instantiate(kanizi, hit.point, Quaternion.LookRotation(hit.normal));
                d = hit.transform.gameObject.GetComponent<Dusman>();
                d.can -= hasar;
                InvokeRepeating("para_al", 2.0f, 5.0f);
                InvokeRepeating("rank_al", 10.0f, 20.0f);
            }
            if (hit.transform.tag == "Helicopter")
            {
                h = hit.transform.gameObject.GetComponent<Helicopter>();
                h.can -= hasar;
                InvokeRepeating("rank_al", 10.0f, 20.0f);
            }

        }

    }
    IEnumerator Reload()
    {
        GunAnimset.SetBool("isReloading", true);
        Canfire = false;
        down.SetActive(false);
        p1.SetActive(false);
        p2.SetActive(false);
        p3.SetActive(false);
        skof.interactable = false;
        SesKaynak.clip = ReloadSound;
        SesKaynak.Play();

        yield return new WaitForSeconds(0.3f);
        GunAnimset.SetBool("isReloading", false);

        yield return new WaitForSeconds(3f);
        AmmoInGun = AmmoInGun + AddableAmmo;
        AmmoInPocket = AmmoInPocket - AddableAmmo;
        Canfire = true;
        down.SetActive(true);
        p1.SetActive(true);
        p2.SetActive(true);
        p3.SetActive(true);
        skof.interactable = true;
    }

    void OnUnscoped()
    {
        ScopeOverlay.SetActive(false);
        weaponCamera.SetActive(true);
        ChrosHair.SetActive(true);
        reloadim.SetActive(true);
        silahimiatma.SetActive(true);
        p1.SetActive(true);
        p2.SetActive(true);
        p3.SetActive(true);
        mainCamera.fieldOfView = normalFOV;
    }
    IEnumerator OnScoped()
    {
        reloadim.SetActive(false);
        silahimiatma.SetActive(false);
        ChrosHair.SetActive(false);
        marketbtn.SetActive(false);
        p1.SetActive(false);
        p2.SetActive(false);
        p3.SetActive(false);
        yield return new WaitForSeconds(.0f);
        weaponCamera.SetActive(false);


        normalFOV = mainCamera.fieldOfView;
        mainCamera.fieldOfView = scopeFOV;
    }
    void para_al()
    {
        GameObject.FindWithTag("pul").GetComponent<Market>().para_artir();
    }
    void rank_al()
    {
        GameObject.FindWithTag("rank").GetComponent<RankSistemi>().puanartir();
    }
    public void skopum()
    {
        isScoped = !isScoped;
        ScopeOverlay.SetActive(isScoped);
        SesKaynak.clip = ScopeSound;
        SesKaynak.Play();

        if (isScoped)
            StartCoroutine(OnScoped());

        else
            OnUnscoped();
    }
    public void skopbagla()
    {
        skop.SetActive(false);
    }
}