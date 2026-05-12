using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class IkinciPanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public bool ikincipanel;

    public void OnPointerDown(PointerEventData data)
    {
        ikincipanel = true;
    }
    public void OnPointerUp(PointerEventData data)
    {
        ikincipanel = false;
    }
}
