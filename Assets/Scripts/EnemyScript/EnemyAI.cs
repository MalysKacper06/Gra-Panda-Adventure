using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum statesOfEnemy
{
    patroll,
    attack,
    rush,
    dead
}
public class EnemyAI : MonoBehaviour
{
    public EnemyClass myEnemy;
    public GameObject player;

    public string name_;
    public float helth;
    

    [SerializeField] float  startPatroll;
    [SerializeField] float  patrollRange;
    public statesOfEnemy states = statesOfEnemy.patroll;

    [SerializeField]Rigidbody rb;
    bool isRight = true;

    bool cooldown = false;
    [SerializeField] SpriteRenderer renderer;
    [SerializeField] Sprite deathSprite;
    public GameObject money;

    public GameObject mySprite;
    public int myFloat;

    public AudioClip a1;
    public AudioClip a2;
    public AudioClip a3;
    public AudioClip clip;

    


    public void OnCreate() {
        helth = myEnemy.helth;
        name_ = myEnemy.name_;
        mySprite = gameObject.transform.GetChild(0).gameObject;
        mySprite.GetComponent<Animator>().SetInteger("typeOfAttacker", myFloat);

    }

    public void Update() {
        mySprite.GetComponent<Animator>().SetInteger("typeOfAttacker", myFloat);
        if (helth <= 0)
        {
            gameObject.transform.Translate(Vector3.up * 0.005f);
        }
        
        if (states == statesOfEnemy.patroll)
        {
            //patrolowanie
            float x1 = startPatroll;
            float x2 = startPatroll + patrollRange;


            if (isRight && gameObject.transform.position.x < x2)
            {
                rb.velocity = new Vector2(myEnemy.speed, 0);
                mySprite.transform.rotation = new Quaternion(0, 180, 0, 0);
            }
            if (!isRight && gameObject.transform.position.x > x1)
            {
                rb.velocity = new Vector2(-myEnemy.speed, 0);
                mySprite.transform.rotation = new Quaternion(0, 0, 0, 0);
            }

            if (isRight && Mathf.Abs(gameObject.transform.position.x - x2) < 1)
            {
                isRight = !isRight;
            }
            if (!isRight && Mathf.Abs(gameObject.transform.position.x - x1) < 1)
            {
                isRight = !isRight;
            }
        }
        else if (states == statesOfEnemy.attack) {
            startPatroll = gameObject.transform.position.x;
            bool isInRange() {

                if (Mathf.Abs(gameObject.transform.position.x - player.transform.position.x) < myEnemy.range)
                {
                    return true;
                }
                else {
                    return false;
                }

            
            
            }


            if (player.transform.position.x > gameObject.transform.position.x && !isInRange()) {
                //print("prawo atak");
                rb.velocity = new Vector2(myEnemy.speed, 0);
                mySprite.transform.rotation = new Quaternion(0, 180, 0, 0);
            }
            if(player.transform.position.x < gameObject.transform.position.x && !isInRange())
            {
                rb.velocity = new Vector2(-myEnemy.speed, 0);
                mySprite.transform.rotation = new Quaternion(0, 0, 0, 0);
                //print("lewo atak");
            }

            if (isInRange())
            {
                if (cooldown==false)
                {
                    StartCoroutine(Attack());
                }
                
                
            }

        }
        

        if (Mathf.Abs(player.transform.position.x - gameObject.transform.position.x) < myEnemy.rangeOfSee)
        {
            states = statesOfEnemy.attack;
            mySprite.GetComponent<Animator>().SetBool("isAttack", true);
        }
        else {
            states = statesOfEnemy.patroll;
            mySprite.GetComponent<Animator>().SetBool("isAttack", false);
        }

        

    
    }

    public void getDamage(float damage) {

        helth -= damage;
        if (helth <= 0) {

            
            renderer.sprite = deathSprite;
            gameObject.GetComponent<BoxCollider>().enabled = false;
            gameObject.transform.localScale = new Vector3(3,3,3);
            states = statesOfEnemy.dead;
            gameObject.GetComponent<Rigidbody>().useGravity = false;
            
            StartCoroutine(flyUp());
            
        }
    }
    
    public IEnumerator flyUp() {

        Destroy(gameObject.transform.GetChild(0).gameObject);
        yield return new WaitForSecondsRealtime(1f);
        
        money.GetComponent<PickUpItems>().moneyCount = Mathf.Floor(myEnemy.helth * 0.75f);
        money.GetComponent<PickUpItems>().Player = player;
        money.transform.position = gameObject.transform.position - new Vector3(0, 4f, 0);
        Instantiate(money);
        player.GetComponent<Stats>().money += Mathf.Floor(myEnemy.helth * 0.75f);
        Destroy(gameObject);
    }


    public IEnumerator Attack() {
       // print("attack");
        cooldown = true;
        if (myEnemy.name == "Archer") {
            clip = a1;
        }
        if (myEnemy.name == "FatMan")
        {
            clip = a2;
        }
        if (myEnemy.name == "LittleBoy")
        {
            clip = a3;
        }
        gameObject.GetComponent<AudioSource>().PlayOneShot(clip);
        yield return new WaitForSecondsRealtime(1.5f);
        player.GetComponent<Stats>().getDamage(myEnemy.damage); 
        cooldown = false;
    }




    


}
