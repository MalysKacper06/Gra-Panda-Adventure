using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BG : MonoBehaviour
{
    [SerializeField] Animator animator;
    bool cooldown = false;


    public void Update()
    {
        if (!cooldown) {
            StartCoroutine(wait());
        }
    }

    public IEnumerator wait()
    {
        cooldown = true;
        animator.SetInteger("type", 0);
        yield return new WaitForSecondsRealtime(10);
        animator.SetInteger("type", 1);
        yield return new WaitForSecondsRealtime(3);
        cooldown = false;
    }
}
