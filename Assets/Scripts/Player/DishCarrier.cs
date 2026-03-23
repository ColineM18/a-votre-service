using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Dish;

public class DishCarrier : MonoBehaviour
{
    public Sprite emptyPlate;
    public Sprite emptyBowl;
    public int dishCount => carriedDishes.Count(c  => c.hiddenDish != null);

    public List<SpriteRenderer> dishes;
    public List<CarryableDish> carriedDishes;
    public Dish topDish => carriedDishes[dishCount - 1].hiddenDish;


    public int maxEmpilement;
    public Vector2 empilementOffset; // empty dish vs food inside

    [HideInInspector]
    public Animator animator;
    DishDatabase db;

    [Serializable]
    public class CarryableDish
    {
        public SpriteRenderer renderer;
        public Dish hiddenDish;
    }
    

    void Start()
    {
        db = GameManager.instance.dishDatabase;
    }

    public void Carry(Dish dish)
    {
        if (dishCount == 0)
        {
            animator.SetTrigger("carry");
        }
        else 
        {
            float yParent = carriedDishes[dishCount - 1].renderer.transform.position.y;
            bool isSlim = carriedDishes[dishCount - 1].hiddenDish.plateEmpty && carriedDishes[dishCount - 1].hiddenDish.infos.plateType == PlateType.Plate;
            float offset = isSlim ? empilementOffset.x : empilementOffset.y;
            SpriteRenderer newDish = carriedDishes[dishCount].renderer;
            newDish.enabled = true;            
            newDish.transform.position = new Vector2(newDish.transform.position.x, yParent + offset);
        }
        SetDish(carriedDishes[dishCount], dish);
    }

    void SetDish(CarryableDish carried, Dish dish)
    {
        if (dish.plateEmpty)
            carried.renderer.sprite = dish.infos.plateType == Dish.PlateType.Plate ? emptyPlate : emptyBowl;
        else
            carried.renderer.sprite = dish.food.sprite;

        carried.hiddenDish = dish; ;
    }

    public void RemoveTopDish()
    {
        CarryableDish topDish = carriedDishes[dishCount - 1];
        Remove(topDish);
    }
    void Remove(CarryableDish dish)
    {
        if (dishCount > 1)
            dish.renderer.enabled = false;
        dish.hiddenDish = null;

        if (dishCount == 0)
            animator.SetTrigger("carry");
    }

    public void CleanDishes()
    {
        for (int pass = 0; pass < carriedDishes.Count; pass++)
        {
            if (carriedDishes[pass].hiddenDish == null || carriedDishes[pass].hiddenDish.plateEmpty)
            {
                CarryableDish dirtyDish = carriedDishes[pass];
                Dish nextDish = null;

                if(pass < carriedDishes.Count - 1)
                {
                    for (int i = pass + 1; i < carriedDishes.Count - 1; i++)
                    {
                        if (carriedDishes[i].hiddenDish != null && !carriedDishes[i].hiddenDish.plateEmpty)
                        {
                            nextDish = carriedDishes[i].hiddenDish;
                            carriedDishes[i].hiddenDish = null;
                            break;
                        }
                    }                    
                }

                if (carriedDishes[pass].hiddenDish != null)
                    Destroy(dirtyDish.hiddenDish.gameObject);

                dirtyDish.hiddenDish = nextDish;

                if(nextDish == null)
                    dirtyDish.renderer.enabled = false;
            }
        }
        if (dishCount == 0)
            animator.SetTrigger("carry");
    }
}
