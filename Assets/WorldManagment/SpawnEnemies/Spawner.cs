using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<EnemyClass> enemiesList;
    public GameObject prefab;
    bool waitTrigger = false;
    public Vector3 coords = new Vector3();
    public GameObject player;

     void Update()
     {
        if (!waitTrigger)
        {
            StartCoroutine(Spawn());
        }
     }
    public IEnumerator Spawn() {

        waitTrigger = true;
        int x = Random.Range(0, 4);
        switch (x) {

            case 0:
                coords = new Vector3(-100, -1.7f, 0);
                break;

            case 1:
                coords = new Vector3(20, -1.7f, 0);
                break;

            case 2:
                coords = new Vector3(-80, -1.7f, 0);
                break;

            case 3:
                coords = new Vector3(40, -1.7f, 0);
                break;



        }
        int a = Random.Range(0, 3);
        yield return new WaitForSecondsRealtime(15);
        prefab.GetComponent<EnemyAI>().myFloat = a;
        prefab.GetComponent<EnemyAI>().myEnemy = enemiesList[a];
        prefab.GetComponent<EnemyAI>().OnCreate();
        prefab.GetComponent<EnemyAI>().player = player;
        
        prefab.transform.position = coords;
        yield return new WaitForSecondsRealtime(0.5f);
        Instantiate(prefab);
        waitTrigger = false;
    }

}
