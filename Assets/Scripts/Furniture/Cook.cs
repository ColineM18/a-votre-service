using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static DishDatabase;

public class Cook : MonoBehaviour
{
    Animator animator;
    public bool cooking;
    public List<TableSet> foodtrail;
    public List<DishData> pendingDishes;
    public GameObject dishPrefab;

    public float cookingTime;
    float cookingTimer;
    GameManager gameManager;

    void Start()
    {
        gameManager = GameManager.instance;
        animator = GetComponent<Animator>();
        animator.SetBool("cooking", cooking);
        animator.SetTrigger("cook");
    }

    public void FinishCooking()
    {
        cookingTimer = 0;
        TableSet freeSpot = foodtrail.FirstOrDefault(s => !s.dish);
        Dish cooked = Instantiate(dishPrefab, freeSpot.transform).GetComponent<Dish>();
        cooked.SetDish(pendingDishes[0]);
        freeSpot.PlaceDish(cooked);
        pendingDishes.RemoveAt(0);
        animator.SetTrigger("cook");
    }

    public void RequestDish(DishData dish, TableSet requester)
    {
        pendingDishes.Add(dish);
        requester.correctDish = dish;
    }

    private void Update()
    {
        bool startCooking = cooking;
        cooking = pendingDishes.Count > 0 && foodtrail.FirstOrDefault(s => !s.dish);
        startCooking = cooking != startCooking && cooking == true;

        animator.SetBool("cooking", cooking);        
        if (cooking)
        {
            if (startCooking)
            {
                gameManager.PlaySFX(gameManager.cooking);
                animator.SetTrigger("cook");
            }                
            cookingTimer += Time.deltaTime;
            if (cookingTimer > cookingTime)
                FinishCooking();
        } 
    }
}
