using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SilahOlaylari : MonoBehaviour{

    RaycastHit hit;
    Obje ob;
    public GameObject[] anaSilahlar;
    public string silahismi,silahismi2;
    public Transform sp;
    public bool anasilah,ikincisilah;
    public Image anaicon, ana2icon, bicaqicon;
    public Text anayazi, ana2yazi;
    public DownTusu downtusu;
    public BicaqPanel bicaqim;
    public IkinciPanel isilahim;
    public bpanel bpanell;
    public TakeTus takebtn;
    public GameObject take;
    public GameObject scop;
    public GameObject scop1;
    public GameObject scop2;

    void Start(){
        silahacma("Bicaq");
    }
    void FixedUpdate(){
        tustakimi ();


        if (silahismi != ""){
            anaicon.enabled = true;
            anaicon.sprite = Resources.Load<Sprite>(silahismi);
            anayazi.text = silahismi;
        } else {
            anaicon.enabled = false;
            anayazi.text = "";
        }
        if (silahismi2 != "")
        {
            ana2icon.enabled = true;
            ana2icon.sprite = Resources.Load<Sprite>(silahismi2);
            ana2yazi.text = silahismi2;
        }
        else
        {
            ana2icon.enabled = false;
            ana2yazi.text = "";
        }

        if (downtusu.down){
            scop.SetActive(false);
            scop1.SetActive(false);
            scop2.SetActive(false);
            if (anasilah){
                silahatma(silahismi);

                if (silahismi2 != ""){
                    silahacma(silahismi2);
                    silahismi = "";
                } else {
                    silahacma("Bicaq");
                    silahismi = "";
                }
            }
            if (ikincisilah){
                silahatma(silahismi2);
                silahacma("Bicaq");
                silahismi2 = "";
            }
        }
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 3))
        {
            if (hit.transform.tag == "AnaSilah")
            {
                take.SetActive(true);
                ob = hit.transform.gameObject.GetComponent<Obje>();
                if (takebtn.taketus){
                    Destroy(hit.transform.gameObject);
                    GetComponent<AudioSource>().Play();
                    if (silahismi == ""){
                        silahismi = ob.isim;
                        silahacma(ob.isim);
                    }
                    else
                    {
                        silahatma(silahismi);
                        silahismi = ob.isim;
                        silahacma(ob.isim);
                    }
                }

            }
            if (hit.transform.tag == "IkinciSilah")
            {
                take.SetActive(true);
                ob = hit.transform.gameObject.GetComponent<Obje>();
                if (takebtn.taketus)
                {
                    Destroy(hit.transform.gameObject);
                    GetComponent<AudioSource>().Play();
                    if (silahismi2 == "")
                    {
                        silahismi2 = ob.isim;
                        silahacma(ob.isim);
                    }
                    else
                    {
                        silahatma(silahismi2);
                        silahismi2 = ob.isim;
                        silahacma(ob.isim);
                    }
                }

            }
            if(hit.transform.tag == "Untagged")
            {
                take.SetActive(false);
            }
        }

    }
    public void tustakimi(){
        if (bpanell.birincipanel && silahismi != "" ){
            silahacma(silahismi);
        }
        if (isilahim.ikincipanel && silahismi2 != ""){
            silahacma(silahismi2);
        }
        if (bicaqim.bicaqpanel){
            silahacma("Bicaq");
        }
    }

    public void silahacma(string isim)
    {
        for (int i = 0;i < anaSilahlar.Length; i++){
            anaSilahlar[i].SetActive(false);
            anasilah = false;
            ikincisilah = false;
        }

        switch (isim){
            case "M416":
         anaSilahlar[0].SetActive(true);
                anasilah = true;
                break;
            case "Ak47":
         anaSilahlar[1].SetActive(true);
                anasilah = true;
                break;
            case "UMP45":
         anaSilahlar[2].SetActive(true);
                anasilah = true;
                break;
            case "M9":
         anaSilahlar[3].SetActive(true);
                ikincisilah = true;
                break;
           case "Bicaq":
         anaSilahlar[4].SetActive(true);
                break;
            case "M249":
         anaSilahlar[5].SetActive(true);
                anasilah = true;
                break;
            case "AWP":
         anaSilahlar[6].SetActive(true);
                anasilah = true;
                break;
            case "MP5K":
         anaSilahlar[7].SetActive(true);
                anasilah = true;
                break;
            case "Deagle":
         anaSilahlar[8].SetActive(true);
                ikincisilah = true;
                break;
            case "SR9":
         anaSilahlar[9].SetActive(true);
                ikincisilah = true;
                break;
            case "Shotgun":
         anaSilahlar[10].SetActive(true);
                anasilah = true;
                break;
            case "KSVK":
         anaSilahlar[11].SetActive(true);
                anasilah = true;
                break;
            case "HK36":
         anaSilahlar[12].SetActive(true);
                anasilah = true;
                break;
            case "Qbz":
         anaSilahlar[13].SetActive(true);
                anasilah = true;
                break;
            case "Scar":
         anaSilahlar[14].SetActive(true);
                anasilah = true;
                break;
            case "M40A3":
         anaSilahlar[15].SetActive(true);
                anasilah = true;
                break;
            case "Revolver":
         anaSilahlar[16].SetActive(true);
                ikincisilah = true;
                break;
            case "Uzi":
         anaSilahlar[17].SetActive(true);
                ikincisilah = true;
                break;
            case "M1Thomp":
         anaSilahlar[18].SetActive(true);
                anasilah = true;
                break;
            case "SA58":
         anaSilahlar[19].SetActive(true);
                anasilah = true;
                break;

        }
    }

    public void silahatma(string isim)
    {
        GameObject silah;
        silah = Resources.Load<GameObject>(isim);
        Instantiate(silah,sp.position,sp.rotation);

    }

}
