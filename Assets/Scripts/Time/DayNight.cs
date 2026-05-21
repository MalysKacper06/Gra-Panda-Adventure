using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DayNight : MonoBehaviour
{
    public int hours;
    public string hours_str;
    public float secounds;
    public string secounds_str;
    public bool isDay = true;
    public Sprite day;
    public Sprite night;
    public GameObject image;
    public GameObject text;

    // Update is called once per frame
    void Update()
    {
        if (hours < 10)
        {
            hours_str = "0" + hours.ToString();
        }
        else
        {
            hours_str = hours.ToString();
        }

        if (secounds < 10)
        {
            secounds_str = "0" + Mathf.Floor(secounds).ToString();
        }
        else
        {
            secounds_str = Mathf.Floor(secounds).ToString();
        }

        text.GetComponent<Text>().text = hours_str + ":" + secounds_str;

        secounds+= 1 * Time.deltaTime;
        if (secounds >= 60) {
            hours++;
            secounds = 0;
        }
        if (hours == 12)
        {
            hours = 0;
            secounds = 0;
            isDay = !isDay;
            if (isDay)
            {
                image.GetComponent<Image>().sprite = day;
            }
            else {
                image.GetComponent<Image>().sprite = night;
            }

        }
    }
}
