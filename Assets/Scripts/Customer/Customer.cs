using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Table;

public class Customer : MonoBehaviour
{
    public List<Customer> group;
    public bool leader => group.Count > 0 ? group[0] == this : true;

    public TableSet place;
    public DishDatabase.DishData pendingMeal;
    public Emote emote;
    public State state;
    public float happiness = 100;
    public bool gotMeal;
    public bool gotDessert;

    bool playerNear => Vector2.Distance(gameManager.player.transform.position, transform.position) < 200f;
    bool complained;
    public enum State
    {
        WaitingForSeat,
        ChoosingMeal,
        WaitingToOrder,
        WaitingForFood,
        Eating,
        WaitingForCheck,
        Leaving
    }

    CharacterMovements movements;
    Animator animator;
    Rigidbody2D rb;
    GameManager gameManager;

    void Start()
    {
        gameManager = GameManager.instance;
        movements = GetComponent<CharacterMovements>();
        movements.ChangeDirection(Vector2.up);
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(gameManager.gameState != GameManager.GameState.Pause)
        {
            if(gameManager.skipTuto)
                happiness -= Time.deltaTime;

            Customer leader = group[0];
            if (leader.state == State.WaitingForSeat)
            {
                if (playerNear)
                    leader.emote.RequestTable();
                else
                    leader.emote.Clear();
            }
            if (happiness < 0 && !complained)
            {
                complained = true;
                if (state == State.WaitingForSeat)
                {
                    gameManager.UpdateScore(happiness);
                    state = State.Leaving;
                    Leave();
                }
                else
                {
                    StartCoroutine(emote.Mood(false, state));
                    gameManager.UpdateScore(-1);
                }
            }
        }
    }

    #region Start
    //Walk into room
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Stop" && state == State.WaitingForSeat)
        {
            movements.ChangeDirection(Vector2.zero);
        }
    }

    //Place at table
    public void Select()
    {
        gameManager.selectedCustomers = group;
    }

    public void Sit(Place spot)
    {
        place = spot.foodSpot;
        Sit(spot.direction);
    }

    public void Sit(CharacterMovements.Direction direction)
    {
        rb.bodyType = RigidbodyType2D.Kinematic;
        emote.Clear();
        movements.move = false;

        int x = direction == CharacterMovements.Direction.Right ? 1 : direction == CharacterMovements.Direction.Left ? -1 : 0;
        int y = direction == CharacterMovements.Direction.Up ? 1 : direction == CharacterMovements.Direction.Down ? -1 : 0;

        animator.SetBool("move", false);
        animator.SetTrigger("sit");
        animator.SetFloat("directionX", x);
        animator.SetFloat("directionY", y);

        state = State.ChoosingMeal;
    }
    #endregion

    #region Order
    public void ReadyToOrder()
    {
        state = State.WaitingToOrder;
        if (leader)
            emote.CallServer();
    }

    public void Order()
    {
        gameManager.Order(group);
    }

    public void Serve(Dish dish)
    {
        state = State.Eating;
        happiness += dish.warmness;
        StartCoroutine(Eat());
    }

    IEnumerator Eat()
    {
        emote.Clear();
        float waitingTime = gameManager.gameState == GameManager.GameState.Tutorial ? gameManager.waitingTimeInTutorial : gameManager.waitingTime;
        yield return new WaitForSeconds(waitingTime * 2);

        place.EmptyPlate();
        if (!gotMeal && happiness > 0)
        {
            gotMeal = true;
            state = State.ChoosingMeal; //dessert
        }
        else
        {
            if (gotMeal)
                gotDessert = true;

            state = State.WaitingForCheck;
            if (group.All(x => x.state == State.WaitingForCheck))
                emote.CallServer();
        }

    }

    public void Check()
    {
        gameManager.Check(place.table);
    }
    #endregion

    public void Interact()
    {
        if (playerNear)
        {
            switch (state)
            {
                case State.WaitingForSeat:
                    Select();
                    Debug.Log("Cliquez sur une table pour installer le groupe");
                    break;
                case State.WaitingToOrder:
                    Order();
                    break;
                case State.WaitingForCheck:
                    Check();
                    break;
            }
        }
        else
            Debug.Log("Trop loin pour interagir");
    }

    public void Leave()
    {
        animator.SetBool("move", true);
        animator.SetTrigger("sit");
        movements.move = true;
        movements.ChangeDirection(Vector2.down);
        rb.bodyType = RigidbodyType2D.Dynamic;
        gameManager.PlaySFX(gameManager.pay);
        if (happiness > 0)
            emote.Happy();
        else
            emote.Sad();

        StartCoroutine(Destroy());
    }    

    IEnumerator Destroy()
    {
        yield return new WaitForSeconds(15f);
        Destroy(gameObject);
    }
}
