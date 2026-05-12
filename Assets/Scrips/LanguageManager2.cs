using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;


public class LanguageManager2 : MonoBehaviour
{
    LanguageSettings2 langset;
    public Text tSecimTr;
    public Text tSecimEng;
    public Text tBUYUKEKRAN;
    public Text tÇÖZÜM;
    public Text tQRAFIK;
    public Text tdilSecimi;
    public Text tDEVAMET;
    public Text tSEÇENEKLER;
    public Text tGERI;
    public Text tSEÇENEKLER2;
    public Text tMARKET;
    public Text tOYUNBITTI;
    public Text tGOREVTAMAMLANDI;
    public Text tSONRA;
    public Text tYENIDEN;
    public Text tDESTROY;
    public Text tIPUCU1;
    public Text tIPUCU2;
    public Text tIPUCU3;
    public Text tIPUCU4;
    public Text tIPUCU5;
    public Text tIPUCU6;
    public Text tIPUCU7;
    public Text tZAMAN;
    public Text tYUKLENIYORYAZI;

    void Update()
    {
        langset = new LanguageSettings2();
        langset = JsonUtility.FromJson<LanguageSettings2>(File.ReadAllText(Application.persistentDataPath + "/langset.json"));

        if (langset.dilSecim2 == 0)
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
        langset = new LanguageSettings2();
        langset.dilSecim2 = 1;
        string jsonData = JsonUtility.ToJson(langset, true);
        File.WriteAllText(Application.persistentDataPath + "/langset.json", jsonData);

        tBUYUKEKRAN.text = "BÜYÜKEKRAN";
        tÇÖZÜM.text = "ÇÖZÜM";
        tQRAFIK.text = "QRAFİK";
        tdilSecimi.text = "DİLSECİMİ";
        tDEVAMET.text = "Devam Et";
        tSEÇENEKLER.text = "Seçenekler";
        tSEÇENEKLER2.text = "Seçenekler";
        tGERI.text = "GERI";
        tMARKET.text = "Silah Dukkani";
        tOYUNBITTI.text = "Oyun Bitti";
        tGOREVTAMAMLANDI.text = "Gorev Tamamlandı!";
        tSONRA.text = "Sıradakı";
        tYENIDEN.text = "Yeniden";
        tDESTROY.text = "Agent : Helikopteri yok et!";
        tIPUCU1.text = "İpucu : Çok Oyunçulu cok yakinda...";
        tIPUCU2.text = "İpucu : Lütfen oyuna 5 yıldız verin";
        tIPUCU3.text = "İpucu : Bu oyun Ninja Studios tarafından yaradıldı";
        tIPUCU4.text = "İpucu : M249 diğer silahlardan cok güçlü";
        tIPUCU5.text = "İpucu : SR9 en hızlı tabancadır";
        tIPUCU6.text = "İpucu : AWP en çok hasar veren nişancı tüfeğidir";
        tIPUCU7.text = "İpucu : Yeni haritalar çok yakında...";
        tZAMAN.text = "Zaman doldu!";
        tYUKLENIYORYAZI.text = "Yükleniyor...";

        tSecimTr.text = "TURKCE";
        tSecimEng.text = "INGILIZCE";


    }
    public void onClickEng()
    {
        langset = new LanguageSettings2();
        langset.dilSecim2 = 0;
        string jsonData = JsonUtility.ToJson(langset, true);
        File.WriteAllText(Application.persistentDataPath + "/langset.json", jsonData);

        tdilSecimi.text = "LANGUAGE";
        tBUYUKEKRAN.text = "FULLSCREEN";
        tÇÖZÜM.text = "RESOLUTION";
        tQRAFIK.text = "GRAPHICS";
        tDEVAMET.text = "Resume";
        tSEÇENEKLER.text = "Options";
        tSEÇENEKLER2.text = "Options";
        tGERI.text = "BACK";
        tMARKET.text = "Weapon Shop";
        tOYUNBITTI.text = "Game Over";
        tGOREVTAMAMLANDI.text = "Mission Complete!";
        tSONRA.text = "Next";
        tYENIDEN.text = "Rety";
        tDESTROY.text = "Agent : Destroy Helicopter";
        tIPUCU1.text = "Clue : Multiplayer coming soon...";
        tIPUCU2.text = "Clue : Please rate this game 5 stars";
        tIPUCU3.text = "Clue : This game created by Ninja Studios";
        tIPUCU4.text = "Clue : M249 strong than other weapons";
        tIPUCU5.text = "Clue : SR9 very fast pistol";
        tIPUCU6.text = "Clue : AWP give strong damage sniper";
        tIPUCU7.text = "Clue : New map coming soon...";
        tZAMAN.text = "Time up!";
        tYUKLENIYORYAZI.text = "Loading...";

        tSecimTr.text = "TURKISH";
        tSecimEng.text = "ENGLISH";
    }
}