using UnityEngine;
using static DishDatabase;

public class TableSet : MonoBehaviour
{
    public bool playerIn;
    public Dish dish;
    public DishData correctDish;

    [HideInInspector]
    public Table table => transform.parent.GetComponentInParent<Table>();
    public  Customer occupant;
    PlayerController player;
    GameManager gameManager;

    void Start()
    {
        gameManager = GameManager.instance;        
    }

        void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            playerIn = true;
            this.player ??= player;

            if (occupant)
                occupant.emote.RemindRequest(occupant.state, true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            playerIn = false;
            if (occupant && (dish == null || dish.infos.ID == correctDish.ID))
            {
                occupant.emote.RemindRequest(occupant.state, false);
            }
                
        }
    }

    public void ClickToPlaceDish()
    {
        if (playerIn && player.dishCarrier.dishCount > 0 && !dish)
        {
            PlaceDish(player.dishCarrier.topDish);
            player.dishCarrier.RemoveTopDish();
            table.clean = false;

            if (occupant && !dish.plateEmpty)
            {
                if(dish.infos.ID == correctDish.ID)
                {
                    occupant.Serve(dish);
                    dish.food.GetComponent<Clickable>().clickable = false;
                }
                else
                {
                    occupant.emote.Refuse();
                }
            }
        }

    }

    public void PlaceDish(Dish placedDish)
    {
        dish = placedDish;

        dish.tableSet = this;
        dish.transform.parent = transform;
        dish.transform.localPosition = Vector3.zero;
        dish.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
        dish.plate.enabled = true;
        dish.food.enabled = !dish.plateEmpty;
        dish.food.GetComponent<Clickable>().clickable = true;
        gameManager.PlaySFX(gameManager.pose);
    }

    public void EmptyPlate()
    {
        dish.food.enabled = false;
        dish.plateEmpty = true;
        dish.food.GetComponent<Clickable>().clickable = true;
    }

    public void RemoveDish()
    {
        if (playerIn && player.dishCarrier.dishCount < player.dishCarrier.maxEmpilement)
        {
            bool finishedEating = occupant && occupant.state ==  Customer.State.ChoosingMeal && dish.plateEmpty && table;

            player.dishCarrier.Carry(dish);
            dish.plate.enabled = false; 
            dish.food.enabled = false;
            dish.food.GetComponent<Clickable>().clickable = false;
            dish.tableSet = null;
            dish.transform.localScale = new Vector3(1f, 1f, 1f);
            dish = null;
            gameManager.PlaySFX(gameManager.pose);

            table?.Cleaning();

            if (finishedEating)
                table.ReadyForNextMeal();
        }
            
    }
}
