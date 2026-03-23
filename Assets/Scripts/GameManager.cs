using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Object References")]
    public PlayerController player;
    public CustomerSpawner customerSpawner;
    public Cook cook;
    public GameObject sendOrder;
    public DishDatabase dishDatabase;
    public GameObject mainMenu;
    public GameObject inGameUI;
    public GameObject tutoCanvas;
    public GameObject endGameCanvas;
    public TextMeshProUGUI scoreDetail;
    public TextMeshProUGUI scoreTotal;

    public AudioSource musicSource;
    public AudioSource audioSource;
    public AudioClip mainAmbiance;
    public AudioClip endDay;
    public AudioClip doorBell;
    public AudioClip error;
    public AudioClip cooking;
    public AudioClip pose;
    public AudioClip wash;
    public AudioClip pay;

    public List<GameObject> clientsPrefabs;
    public List<int> customerGroupSizes; //to control the difficulty, if empty it's just random 
    [HideInInspector]
    public List<Customer> selectedCustomers; //to be placed at a table

    [Header("Game settings")]
    public GameState gameState;
    public bool skipTuto;
    public float waitingTimeInTutorial;
    public float waitingTime;

    //public float gameTimer;
    public float dayTimer;
    public float dayDuration;
    public float spawnInterval;    

    [Header("Scores")]
    int happyCustomers;
    int unhappyCustomers;
    int mealServed;
    int dessertServed;

    public enum GameState
    {
        Tutorial,
        Gameplay,
        Pause,
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        gameState = GameState.Pause;
    }

    public void StartGame()
    {
        mainMenu.gameObject.SetActive(false);
        tutoCanvas.gameObject.SetActive(true);
    }

    public void OpenHelp()
    {
        Pause();
        tutoCanvas.gameObject.SetActive(!tutoCanvas.activeInHierarchy);
    }

    public void Pause()
    {
        if (gameState == GameState.Pause)
        {
            gameState = skipTuto ? GameState.Gameplay : GameState.Tutorial;
            player.GetComponent<CharacterMovements>().move = true;
        }
        else
        {
            gameState = GameState.Pause;
            player.GetComponent<CharacterMovements>().move = false;
        }
        inGameUI.gameObject.SetActive(!inGameUI.activeInHierarchy);
    }

    void Update()
    {
        if (gameState != GameState.Pause)
        {
            //gameTimer += Time.deltaTime;
            dayTimer += Time.deltaTime;

            if (dayTimer > dayDuration)
                EndDay();
        }
    }

    public void EndDay()
    {
        bool allTableEmpty = customerSpawner.tableInfos.Where(t => t.occupied).ToList().Count == 0;
        bool allTableClean= customerSpawner.tableInfos.Where(t => !t.clean).ToList().Count == 0;
        bool dishClean= player.dishCarrier.dishCount == 0;
        if (allTableEmpty && allTableClean && dishClean)
        {
            musicSource.Stop();
            musicSource.PlayOneShot(endDay);
            ShowScore();
        }            
    }
        
    public void UpdateScore(float add)
    {
        if(add<0)
            unhappyCustomers++;
        else
            happyCustomers++;

        //ShowScoreDebug();
    }  

    public void ChooseMeal(List<Customer> customers)
    {
        float timer = gameState == GameState.Tutorial ? waitingTimeInTutorial : waitingTime;
        StartCoroutine(ChooseMeal(customers, timer));
    }

    IEnumerator ChooseMeal(List<Customer> customers, float waitingTime)
    {
        waitingTime /= customers.Count + 1;

        yield return new WaitForSeconds(waitingTime);
        foreach (Customer customer in customers)
            customer.emote.Waiting();

        foreach (Customer customer in customers)
        {
            customer.pendingMeal = dishDatabase.GetRandom(customer.gotMeal);
            if (!customer.leader)
            {
                yield return new WaitForSeconds(waitingTime);
                customer.emote.Clear();
            }

        }
        yield return new WaitForSeconds(waitingTime);

        Customer leader = customers[0];
        leader.ReadyToOrder();
    }

    public void Order(List<Customer> customers)
    {
        StartCoroutine(SendOrder(customers));
    }

    IEnumerator SendOrder(List<Customer> customers)
    {
        foreach (Customer customer in customers)
        {
            customer.state = Customer.State.WaitingForFood;
            customer.emote.ShowMeal(customer.pendingMeal);
            yield return new WaitForSeconds(1f);

            SendOrderAnimation order = Instantiate(sendOrder, customer.emote.food.transform.position, Quaternion.identity, transform).GetComponent<SendOrderAnimation>();
            order.StartAnimation(cook.transform.position, customer.pendingMeal, customer.place);
            customer.emote.Clear();
        }

    }

    public void Check(Table table)
    {
        foreach (Table.Place place in table.places)
        {
            UpdateScore(place.customer.happiness);
            place.customer.state = Customer.State.Leaving;
            if (place.customer.gotMeal)
                mealServed++;
            if (place.customer.gotDessert)
                dessertServed++;
        }

        table.FreeTable();

        if (gameState == GameManager.GameState.Tutorial)
        {
            gameState = GameManager.GameState.Gameplay;
            skipTuto = true;
        }
    }


    void ShowScoreDebug()
    {
        inGameUI.transform.GetChild(3).gameObject.SetActive(true);
        //int happyClients = scores.Count(c => c > 0);
        scoreDetail.text = $"Nombre de clients satisfaits : {happyCustomers}" +
            $"\r\nNombre de clients mécontents : {unhappyCustomers}" +
            $"\r\nRepas servis : {mealServed}" +
            $"\r\nDesserts servis : {dessertServed}";
        scoreTotal.text = $"Total : {(float)happyCustomers / (happyCustomers+ unhappyCustomers) * 100f} %";
    }

    public void ShowScore()
    {
        Pause();
        endGameCanvas.SetActive(true);
        scoreDetail.text = $"Nombre de clients satisfaits : {happyCustomers}" +
            $"\r\nNombre de clients mécontents : {unhappyCustomers}" +
            $"\r\nRepas servis : {mealServed}" +
            $"\r\nDesserts servis : {dessertServed}";
        scoreTotal.text = $"Total : {Mathf.Round((float)happyCustomers / (happyCustomers + unhappyCustomers) * 100f)} %";

    }

    public void ReloadGame()
    {
        //reset score and day
        happyCustomers = 0;
        unhappyCustomers = 0;
        dayTimer = 0;
        mealServed = 0;
        dessertServed = 0;

        endGameCanvas.SetActive(false);
        musicSource.Play();
        Pause();
    }

    public void PlaySFX(AudioClip sfx)
    {
        audioSource.PlayOneShot(sfx);
    }
}
