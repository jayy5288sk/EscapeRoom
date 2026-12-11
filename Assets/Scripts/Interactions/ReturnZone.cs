using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ReturnZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        ReturnItem item = other.GetComponentInParent<ReturnItem>();
 
        if (item != null)
        {
            item.InPlace();
        }
    }
}
