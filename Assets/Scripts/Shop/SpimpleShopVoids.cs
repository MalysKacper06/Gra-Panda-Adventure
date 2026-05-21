using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpimpleShopVoids : MonoBehaviour
{
    [SerializeField] Inventory iv;
    [SerializeField] Stats stats;


    public void Buy(ItemClass item) {

        if (stats.money >= item.priceOfBuy && iv.items.Count < iv.slots)
        {
            iv.Add(item);
            stats.money -= item.priceOfBuy;
        }

    
    }

    public void sell(ItemClass item) {

        if (iv.items.Contains(item)) {
            iv.Remove(item);
            stats.money += item.priceOfBuy;
        }
    
    }

}
