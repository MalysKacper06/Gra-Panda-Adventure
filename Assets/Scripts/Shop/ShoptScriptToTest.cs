using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShoptScriptToTest : MonoBehaviour
{
    [SerializeField] SpimpleShopVoids voids;
    public ItemClass item;
    public void click()
    {
        print("kupione");
        voids.Buy(item);
    }

    

}
