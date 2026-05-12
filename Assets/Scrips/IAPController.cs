using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Purchasing;

public class IAPController : MonoBehaviour
{
    public Market m;
    public void OnPurchaseComplete(Product product)
    {
        if (product.definition.id == "point_1") m.para += 1000;
        else if (product.definition.id == "5dollar") m.para += 7000;
        else if (product.definition.id == "10dollar") m.para += 16000;
        else if (product.definition.id == "50dollar") m.para += 100000;
        PlayerPrefs.SetFloat("Paramiz", m.para);
    }
    public void OnPurchaseFailure(Product product, PurchaseFailureReason reason)
    {
        Debug.Log("Purchase of product " + product.definition.id + " failed because " + reason);
    }
}
