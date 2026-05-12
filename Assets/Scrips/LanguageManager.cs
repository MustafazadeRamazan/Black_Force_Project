using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;


public class LanguageManager : MonoBehaviour
{
    LanguageSettings langset;
    public Text tOYNA;
    public Text tCOKYAKINDA;
    public Text tMULTIPLAYER;
    public Text tYARATICI;
    public Text tHABERLER;
    public Text tYUKLENIYOR;
    public Text tCOKYAKINDA2;
    public Text tMULTIPLAYER2;
    public Text tGERI;
    public Text tNOT;
    public Text tBUG;
    public Text tTAKİBA;
    public Text tAYARLAR;
    public Text tAYARLAR2;
    public Text tKREDI;
    public Text tKREDI2;
    public Text tCIKIS;
    public Text tGERI2;
    public Text tBUYUKEKRAN;
    public Text tÇÖZÜM;
    public Text tQRAFIK;
    public Text tSES;
    public Text tdilSecimi;
    public Text TEKLI;
    public Text GEREKLIPUAN;
    public Text tSecimTr;
    public Text tSecimEng;
    public Text tIPUCU1;
    public Text tIPUCU2;
    public Text tIPUCU3;
    public Text tIPUCU4;
    public Text tIPUCU5;
    public Text tIPUCU6;
    public Text tIPUCU7;
    public Text tPROFIL;
    public Text tKAYDET;
    public Text tMAĞAZA;
    public Text tGERI4;

    void Update()
    {
        langset = new LanguageSettings();
        langset = JsonUtility.FromJson<LanguageSettings>(File.ReadAllText(Application.persistentDataPath + "/langset.json"));
        if (langset.dilSecim == 0)
        {
            onClickEng();
        }
        else
        {
            onClickTr();
        }
    }
    public void onClickTr()
    {
        langset = new LanguageSettings();
        langset.dilSecim = 1;
        string jsonData = JsonUtility.ToJson(langset, true);
        File.WriteAllText(Application.persistentDataPath + "/langset.json", jsonData);
     
        tOYNA.text = "Oyuna Başla";
        tCOKYAKINDA.text = "Çok yakında...";
        tMULTIPLAYER.text = "Çok oyunçulu";
        tYARATICI.text = "Yaratıcı";
        tHABERLER.text = "Haberler";
        tYUKLENIYOR.text = "Yükleniyor...";
        tCOKYAKINDA2.text = "Çok yakında...";
        tMULTIPLAYER2.text = "Çok oyunçulu";
        tAYARLAR.text = "Ayarlar";
        tAYARLAR2.text = "Ayarlar";
        tKREDI.text = "Kredi";
        tKREDI2.text = "Kredi";
        tCIKIS.text = "Çıkış";
        tdilSecimi.text = "DİLSECİMİ";
        TEKLI.text = "Tekli";
        GEREKLIPUAN.text = "Gerekli Puan :";
        tGERI.text = "GERI";
        tGERI2.text = "GERI";
        tNOT.text = "NOT!";
        tBUG.text = "Eğer oyunda bug buldunsa ekran alıntısı yapıp Both Developer ile paylasın";
        tTAKİBA.text = "İnstagramdan takib et ve Youtube kanalina abone ol";
        tBUYUKEKRAN.text = "BÜYÜKEKRAN";
        tÇÖZÜM.text = "ÇÖZÜM";
        tQRAFIK.text = "QRAFİK";
        tSES.text = "SES";
        tIPUCU1.text = "İpucu : Çok Oyunçulu cok yakinda...";
        tIPUCU2.text = "İpucu : Lütfen oyuna 5 yıldız verin";
        tIPUCU3.text = "İpucu : Bu oyun Both Developer tarafından yaradıldı";
        tIPUCU4.text = "İpucu : M249 diğer silahlardan cok güçlü";
        tIPUCU5.text = "İpucu : SR9 en hızlı tabancadır";
        tIPUCU6.text = "İpucu : AWP en çok hasar veren nişancı tüfeğidir";
        tIPUCU7.text = "İpucu : Yeni haritalar çok yakında...";
        tPROFIL.text = "Profil Görüntüsü";
        tKAYDET.text = "Kaydet";
        tMAĞAZA.text = "BC Mağazası";
        tGERI4.text = "GERI";

        tSecimTr.text = "TURKCE";
        tSecimEng.text = "INGILIZCE";


    }
    public void onClickEng()
    {
        langset = new LanguageSettings();
        langset.dilSecim = 0;
        string jsonData = JsonUtility.ToJson(langset, true);
        File.WriteAllText(Application.persistentDataPath + "/langset.json", jsonData);

        tOYNA.text = "Start Game";
        tCOKYAKINDA.text = "Coming soon...";
        tMULTIPLAYER.text = "Multiplayer";
        tYARATICI.text = "Creators";
        tHABERLER.text = "News";
        tYUKLENIYOR.text = "Loading...";
        tCOKYAKINDA2.text = "Coming soon...";
        tMULTIPLAYER2.text = "Multiplayer";
        tAYARLAR.text = "Settings";
        tAYARLAR2.text = "Settings";
        tKREDI.text = "Credits";
        tKREDI2.text = "Credits";
        tCIKIS.text = "Exit";
        tdilSecimi.text = "LANGUAGE";
        TEKLI.text = "Single";
        GEREKLIPUAN.text = "Necessary Point :";
        tGERI.text = "BACK";
        tGERI2.text = "BACK";
        tNOT.text = "NOTE!";
        tBUG.text = " İf you find bug,screen shot this bug and share with Both Developer";
        tTAKİBA.text = "Follow Instagram and Subcribe Youtube channel";
        tBUYUKEKRAN.text = "FULLSCREEN";
        tÇÖZÜM.text = "RESOLUTION";
        tQRAFIK.text = "GRAPHICS";
        tSES.text = "VOLUME";
        tIPUCU1.text = "Clue : Multiplayer coming soon...";
        tIPUCU2.text = "Clue : Please rate this game 5 stars";
        tIPUCU3.text = "Clue : This game created by Both Developer";
        tIPUCU4.text = "Clue : M249 strong than other weapons";
        tIPUCU5.text = "Clue : SR9 very fast pistol";
        tIPUCU6.text = "Clue : AWP give strong damage sniper";
        tIPUCU7.text = "Clue : New map coming soon...";
        tPROFIL.text = "Profile Image";
        tKAYDET.text = "Save";
        tMAĞAZA.text = "BC Store";
        tGERI4.text = "BACK";

        tSecimTr.text = "TURKISH";
        tSecimEng.text = "ENGLISH";
    }
}