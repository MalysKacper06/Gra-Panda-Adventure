using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveTester : MonoBehaviour
{
    public ItemClass item;
    public Inventory iv;
    public void OnMouseDown()
    {
        iv.Remove(item);
    }
}
