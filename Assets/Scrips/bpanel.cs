using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class bpanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public bool birincipanel;

    public void OnPointerDown(PointerEventData data)
    {
        birincipanel = true;
    }
    public void OnPointerUp(PointerEventData data)
    {
        birincipanel = false;
    }
}
