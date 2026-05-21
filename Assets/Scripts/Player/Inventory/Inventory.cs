using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Inventory : MonoBehaviour
{
    public List<ItemClass> items;
    public List<int> countOfItems;

    
    //obiekty dzieci
    [SerializeField] GameObject texts;
    [SerializeField] GameObject sprites;

    //listy przedmiotów potrzebnych do wizualizacji naszego eq
    public List<Image> spritesofItems;
    public List<Text> textsOfItems;
    public int slots = 11;
    public Sprite empty;
    public ItemClass arrow;
    private void Start()
    {
        //przypisanie slotów do ich list, aby nie trzeba by³o robiæ tego "rêcznie"
        for(int i=0; i<slots; i++)
        {
            textsOfItems.Add(texts.transform.GetChild(i).gameObject.GetComponent<Text>());
            spritesofItems.Add(sprites.transform.GetChild(i).gameObject.GetComponent<Image>());
        }
        Add(arrow);
        Add(arrow);
        Add(arrow);
    }

    //rozwi¹zanie jest wykorzystywane ca³y czas jednak, dzieki temu slot eq jest na bierz¹co odœwie¿any
    private void Update()
    {
        for (int x = 0; x < textsOfItems.Count; x++) {

            if (items.Count > x)
            {
                textsOfItems[x].text = countOfItems[x].ToString();
                spritesofItems[x].sprite = items[x].sprite;

            }
            else {
                textsOfItems[x].text = "";
                spritesofItems[x].sprite = empty;
            }
            
        
        }
    }


    public void Add(ItemClass item) {

        
        if (items.Contains(item))
        {
            countOfItems[itemIndex(item)] += 1;

        }
        else {
            items.Add(item);
            countOfItems.Add(1);
            
            
        }
        

    }

    //znajduje indeks itemu - mo¿e byæ u¿yte w liœcie itemów oraz liœcie ich liczb
    public int itemIndex(ItemClass item) {
        int i = 0;
        for (; i < items.Count; i++)
        {
            if (items[i] == item)
            {
                break;
            }

        }

        return  i;
    }


    public void Remove(ItemClass item)
    {
        int selected = itemIndex(item);
        if (countOfItems[selected] > 1)
        {

            countOfItems[selected]--;
            

        }
        else {
            items.Remove(items[selected]);
            countOfItems.Remove(countOfItems[selected]);
            
            
        }

    }




}
