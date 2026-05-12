using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SaveName : MonoBehaviour {
    public Text NameBox;
	void Update () {
        NameBox.text = PlayerPrefs.GetString("name");
    }
}
