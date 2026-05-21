using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum typeOfEnemy {
    meele,
    shooter
    
}

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Create New Enemy")]
public class EnemyClass : ScriptableObject
{
    public string name_;
    public float helth;
    public float damage;
    public float range;
    public float rangeOfSee;
    public typeOfEnemy type;
    public float speed;
    


}
