using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelayedStartScript : MonoBehaviour {

    public GameObject countDown;
    public GameObject ayarlar;
    public GameObject map;
    public GameObject shop;

    void Start () {
        StartCoroutine("StartDelay");
    }
	

	void Update () {
		
	}
    IEnumerator StartDelay()
    {
        Time.timeScale = 0;
        ayarlar.SetActive(false);
        map.SetActive(false);
        float pauseTime = Time.realtimeSinceStartup + 10f;
        while (Time.realtimeSinceStartup < pauseTime)
            yield return 0;
        countDown.gameObject.SetActive(false);
        Time.timeScale = 1;
        ayarlar.SetActive(true);
        map.SetActive(true);
        shop.SetActive(false);
    }
}
