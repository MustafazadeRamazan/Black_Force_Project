using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ReloadTusu : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public bool reload;

    public void OnPointerDown(PointerEventData data)
    {
        reload = true;
    }
    public void OnPointerUp(PointerEventData data)
    {
        reload = false;
    }
}
