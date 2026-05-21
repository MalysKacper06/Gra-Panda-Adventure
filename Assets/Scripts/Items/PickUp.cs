using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public Inventory iv;
    public ItemClass item;

    public void OnMouseDown()
    {
        iv.Add(item);
        Destroy(gameObject);
    }

}
