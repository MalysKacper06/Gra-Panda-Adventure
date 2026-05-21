using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="New Item", menuName ="Create New Item")]
public class ItemClass : ScriptableObject
{
    public int ID;
    public string nameOfItem;
    public string desc;
    public Sprite sprite;
    public float priceOfBuy;
    public float priceOfSell;
}
