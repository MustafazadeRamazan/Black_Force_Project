using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AtesTusu : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{

    public bool ates;
        
    public void OnPointerDown(PointerEventData data)
    {
        ates = true;
    }
    public void OnPointerUp(PointerEventData data)
    {
        ates = false;
    }
}
