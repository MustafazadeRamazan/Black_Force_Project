using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Objesil : MonoBehaviour
{
    public float sure;
    void Start()
    {
        Destroy(gameObject, sure);
    }
}
