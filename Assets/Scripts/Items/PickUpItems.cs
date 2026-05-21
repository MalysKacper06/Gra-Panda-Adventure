using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpItems : MonoBehaviour
{
    public float moneyCount;
    public GameObject Player;
    public void OnMouseEnter()
    {
        Player.GetComponent<Stats>().money+=moneyCount;
        Destroy(gameObject);
        //kom
    }
}
