using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class useInventoryItem : MonoBehaviour
{
    public int index;
    public ItemClass item;
    public Inventory iv;
    public Stats stats;
    public AttackScript attack;

    public void Update()
    {
        if (iv.items.Count > index)
        {
            item = iv.items[index];
        }
        
    }

    public void use()
    {
        int x = item.ID;
        if (iv.items.Contains(item))
        {


            switch (x)
            {
                case 1:
                    attack.attackBonus += 5;
                    break;

                case 2:
                    stats.money += Random.Range(0, 30);
                    break;
                case 3:
                    stats.damageProtected -= 0.1f;
                    break;
                case 4:
                    stats.health = stats.maxHealth;
                    break;
                case 5:
                    stats.maxHealth += 50;
                    break;
            }
        }

        iv.Remove(item);
    }

}
