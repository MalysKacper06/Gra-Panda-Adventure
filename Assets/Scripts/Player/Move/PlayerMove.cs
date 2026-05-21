using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{

    CharacterController cc;
    public float leftRight;
    [SerializeField]float jump;
    public float speed;
    [SerializeField] GameObject mySprite;
    public bool cooldown = false;
    public AttackScript attack;
    public GameObject Inventory;
    public bool isOpen = false;
    

    
    void Awake()
    {
        cc = gameObject.GetComponent<CharacterController>(); 

    }

    void Update()
    {
        leftRight = 0f;
        jump = Mathf.Clamp(jump, -5f, 5f);

       

        if (Input.GetKeyDown(KeyCode.I))
        {
            isOpen = true;
            Inventory.SetActive(isOpen);
            gameObject.GetComponent<CharacterController>().enabled = false;
            gameObject.GetComponent<AttackScript>().enabled = false;
            gameObject.GetComponent<AnimationController>().enabled = false;

        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isOpen = false;
            Inventory.SetActive(isOpen);
            gameObject.GetComponent<CharacterController>().enabled = true;
            gameObject.GetComponent<AttackScript>().enabled = true;
            gameObject.GetComponent<AnimationController>().enabled = true;
        }

        jump -= Physics.gravity.y *-1* Time.deltaTime;

        if (Input.GetKey(KeyCode.D) && (!Input.GetKey(KeyCode.A))&&!cooldown) {
            //print("Prawo");
            leftRight = speed;
            mySprite.transform.rotation = new Quaternion(0, 180, 0, 0);
            attack.ray = new Ray(transform.position, Vector3.right);

        }
        if (Input.GetKey(KeyCode.A) && (!Input.GetKey(KeyCode.D)) && !cooldown)
        {
            //print("Lewo");
            leftRight = -speed;
            mySprite.transform.rotation = new Quaternion(0, 0, 0, 0);
            attack.ray = new Ray(transform.position, Vector3.left);
        }

        if ((Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.W))&&cc.isGrounded && !cooldown)
        {
            jump = 5;
        }

        Vector2 move_ = new Vector2(leftRight, jump);
        cc.Move(move_ * Time.deltaTime);


    }
}
