using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Stats : MonoBehaviour
{
    public Text text_money;
    public Scrollbar scrollbar_helth;
    public AudioClip deadSound;

    public void Update()
    {
        text_money.text = money.ToString();
        scrollbar_helth.size = health / maxHealth;
        if (health <= 0)
        {
            StartCoroutine(deadPlayer());
        }
    }

    //wszelkie zmienne/fnk zwi¹zane ze zdrowiem gracza
    public float health;
    public float maxHealth;

    public float money;
    public void addHelth(float healing) {
        health += health;
    }
    public void addMaxHelth(float addedHelth) {
        maxHealth += addedHelth;
    }

    //damage przyjmowany na gracza/ochrona dawana przez mikstury/pancerz
    public float damageProtected=1.00f;
    //funkcja dzia³a tak, ¿e pocz¹tkowa wartoœæ to 1.00f - 100%, jednak po zakupie czegoœ co wzmocni
    //pancerz etc. procent zmaleje np. o 5% tj 0.05f
    public void upgradeProtect(float puchasedProtect) {
        damageProtected -= puchasedProtect;
    }
    public void getDamage(float damage) {
        health -= (damage * damageProtected);
    }

    public IEnumerator deadPlayer()
    {
        gameObject.GetComponent<CharacterController>().enabled = false;
        gameObject.GetComponent<AttackScript>().enabled = false;
        gameObject.GetComponent<AnimationController>().enabled = false;
        scrollbar_helth.gameObject.SetActive(false);
        gameObject.GetComponent<AudioSource>().PlayOneShot(deadSound);
        yield return new WaitForSecondsRealtime(5f);
        SceneManager.LoadScene(0);
        
    }

}
