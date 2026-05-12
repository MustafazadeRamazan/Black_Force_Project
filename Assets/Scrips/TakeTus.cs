using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TakeTus : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public bool taketus;

    public void OnPointerDown(PointerEventData data)
    {
        taketus = true;
    }
    public void OnPointerUp(PointerEventData data)
    {
        taketus = false;
    }
}
