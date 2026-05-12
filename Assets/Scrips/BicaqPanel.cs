using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BicaqPanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public bool bicaqpanel;

    public void OnPointerDown(PointerEventData data)
    {
        bicaqpanel = true;
    }
    public void OnPointerUp(PointerEventData data)
    {
        bicaqpanel = false;
    }
}
