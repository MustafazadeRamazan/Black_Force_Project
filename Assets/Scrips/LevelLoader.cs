using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class LevelLoader : MonoBehaviour{
    public int ipucusayi;
    public GameObject loadingScreen;
    public Slider slider;
    public Text progressText;
    public GameObject ipucuyazi1;
    public GameObject ipucuyazi2;
    public GameObject ipucuyazi3;
    public GameObject ipucuyazi4;
    public GameObject ipucuyazi5;
    public GameObject ipucuyazi6;
    public GameObject ipucuyazi7;

    void Start()
    {
        ipucusayi = Random.Range(1, 8);
    }

     void Update()
    {
        if (ipucusayi == 1)
        {
            ipucuyazi1.SetActive(true);
        }
        if (ipucusayi == 2)
        {
            ipucuyazi2.SetActive(true);
        }
        if (ipucusayi == 3)
        {
            ipucuyazi3.SetActive(true);
        }
        if (ipucusayi == 4)
        {
            ipucuyazi4.SetActive(true);
        }
        if (ipucusayi == 5)
        {
            ipucuyazi5.SetActive(true);
        }
        if (ipucusayi == 6)
        {
            ipucuyazi6.SetActive(true);
        }
        if (ipucusayi == 7)
        {
            ipucuyazi7.SetActive(true);
        }
    }

    public void LoadLevel (int sceneIndex){
        StartCoroutine(LoadAsynchronously(sceneIndex));
    }

    IEnumerator LoadAsynchronously(int sceneIndex) {

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);

        loadingScreen.SetActive(true);
         while (!operation.isDone)

        {   
        float progress = Mathf.Clamp01(operation.progress / .9f);

         slider.value = progress;
         progressText.text = progress * 100f +"";


        yield return null;
    }
}   
} 
