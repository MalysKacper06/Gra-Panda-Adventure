using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetInOut : MonoBehaviour
{
    [SerializeField]bool isIn = false;
    [SerializeField] GameObject player;
    [SerializeField] GameObject hint;
    [SerializeField] GameObject shop;

    public void Update()
    {
        if (!player.GetComponent<PlayerMove>().isOpen&&(Mathf.Abs(gameObject.transform.position.x - player.transform.position.x) < 6 || Mathf.Abs(player.transform.position.x +255) < 3))
        {
            hint.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                isIn = !isIn;

                if (isIn) {
                    print("in");
                    player.GetComponent<CharacterController>().enabled = false;
                    player.transform.position = new Vector3(-250f, 12f, 0f);
                    player.GetComponent<CharacterController>().enabled = true;
                } else {
                    print("out");
                    player.GetComponent<CharacterController>().enabled = false;
                    player.transform.position = gameObject.transform.position + new Vector3(0f,-5f,-0.5f);
                    player.GetComponent<CharacterController>().enabled = true;
                }
            }
        }
        else 
        {
            hint.SetActive(false);
        }


        if (Mathf.Abs(player.transform.position.x + 246) < 2 && !player.GetComponent<PlayerMove>().isOpen)
        {
            hint.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                shop.SetActive(true);
                player.GetComponent<CharacterController>().enabled = false;
                player.GetComponent<PlayerMove>().enabled = false;
                player.GetComponent<AttackScript>().enabled = false;
                player.GetComponent<AnimationController>().enabled = false;
            }
            if (Input.GetKeyDown(KeyCode.Escape)) {
                shop.SetActive(false);
                player.GetComponent<CharacterController>().enabled = true;
                player.GetComponent<PlayerMove>().enabled = true;
                player.GetComponent<AttackScript>().enabled = true;
                player.GetComponent<AnimationController>().enabled = true;
            }
        }
        


    }
}
