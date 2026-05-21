using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public enum weapon {
    sword,
    gun
}
public class AnimationController : MonoBehaviour
{

    public Animator animator;
    public PlayerMove move;
    public weapon weaponChosen = weapon.sword;
    public int statment;
    public GameObject sprite;
    public GameObject player;
    public AttackScript attack;
    void Awake()
    {
        
    }

    // Update is called once per frame
    public void Update()
    {
        

        animator.SetInteger("typeOfAnimation", statment);

        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            
            weaponChosen = weapon.sword;
        }

        if (Input.GetKeyDown(KeyCode.Alpha2)) {
            weaponChosen = weapon.gun;
        }


        
            if (weaponChosen == weapon.sword && move.leftRight == 0) {
                sprite.transform.position = player.transform.position;
                statment = 5;
                //if (Input.GetMouseButton(0) && attack.cooldown)
                // {
                //     statment = 3;
                // }
            }
            if (weaponChosen == weapon.gun && move.leftRight == 0)
            {
                sprite.transform.position = player.transform.position + new Vector3(0, 1.3f, 0);
                statment = 4;
                //if (Input.GetMouseButton(0) && attack.cooldown)
                //{
                //    statment = 2;
                //}
            }
            if (weaponChosen == weapon.sword && move.leftRight != 0) {
                sprite.transform.position = player.transform.position;
                statment = 0;
                //if (Input.GetMouseButton(0) && attack.cooldown)
                //{

                //    statment = 3;
                // }
            }
      
        

        if (weaponChosen == weapon.gun && move.leftRight != 0)
        {
            sprite.transform.position = player.transform.position + new Vector3(0, 1.3f, 0);
            statment = 1;
            //if (Input.GetMouseButton(0)&& attack.cooldown) {
            //    statment = 2;
            //}
        }

        if (animator.GetCurrentAnimatorClipInfo(0)[0].clip.name.ToString() == "slice")
        {
            sprite.transform.position = player.transform.position + new Vector3(0, 1.3f, 0);
        }

        if (animator.GetCurrentAnimatorClipInfo(0)[0].clip.name.ToString() == "slice" || animator.GetCurrentAnimatorClipInfo(0)[0].clip.name.ToString() == "shoot")
        {
            move.cooldown = true;
        }
        else { move.cooldown = false; }


    }
}
