using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum typeOfWeapon
{
    sword,
    gun
}
public class AttackScript : MonoBehaviour
{
    public typeOfWeapon currentWeapon;
    public float damage;
    public float range;
    public bool cooldown = false;
    public AnimationController controller;
    public Ray ray;
    RaycastHit hit;
    public int arrows;
    public ItemClass arrow;
    public Inventory iv;
    public float attackBonus=0;
    public AudioClip audioSword;
    public AudioClip audioShoot;
    public AudioClip clip;

    public void Update()
    {
        if (iv.items.Contains(arrow))
        {
            for (int i = 0; i < iv.items.Count; i++)
            {

                if (iv.items[i] == arrow)
                {
                    arrows = iv.countOfItems[i];
                }
            }
        }
        else {
            arrows = 0;
        }

        if (Input.GetKey(KeyCode.Alpha1))
        {
            currentWeapon = typeOfWeapon.sword;
        }
        if (Input.GetKey(KeyCode.Alpha2))
        {
            currentWeapon = typeOfWeapon.gun;
        }
        if(currentWeapon == typeOfWeapon.sword)
        {
            damage = 20+attackBonus;
            range = 2;
            clip = audioSword;
        }
        else
        {
            damage = 10+attackBonus;
            range = 15;
            clip = audioShoot;

        }

        if (Input.GetMouseButton(0)&&!cooldown)
        {
            if((currentWeapon == typeOfWeapon.sword) || (currentWeapon == typeOfWeapon.gun && arrows>0))
            {
                StartCoroutine(attack());
            }
            
        }

    }

    IEnumerator attack()
    {
        int cntrl = 0;
        cntrl = controller.statment;
        gameObject.GetComponent<AudioSource>().PlayOneShot(clip);
        if (cntrl == 5 || cntrl == 0)
        {
            controller.animator.SetInteger("typeOfAnimation", 3);
            controller.sprite.transform.position = controller.player.transform.position + new Vector3(0, 1.3f, 0);
            controller.move.cooldown = true;
            controller.enabled = false;
        }

        if (cntrl == 4 || cntrl == 1)
        {
            controller.animator.SetInteger("typeOfAnimation", 2);
            controller.sprite.transform.position = controller.player.transform.position + new Vector3(0, 1.3f, 0);
            controller.move.cooldown = true;
            controller.enabled = false;
        }

        cooldown = true;
        // print("atag gracza");

       if(Physics.Raycast(ray, out hit, range))
       {
            //print(hit.collider.gameObject.name);
            if (hit.collider.tag == "enemy") {
                hit.collider.gameObject.GetComponent<EnemyAI>().getDamage(damage);
            }
            
       }
        
        yield return new WaitForSecondsRealtime(0.5f);
        controller.enabled = true;
        controller.move.cooldown = false;
        cooldown = false;
        if(currentWeapon == typeOfWeapon.gun)
        {
            iv.Remove(arrow);
        }
        

    }
}
