using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameManager;

public class CustomerSpawner : MonoBehaviour
{
    public List<Table> tableInfos;
    public int maxCustomerWaiting = 5;


    GameManager gameManager;
    List<GameObject> clientsPrefabs => gameManager.clientsPrefabs;
    List<int> groupSizes => gameManager.customerGroupSizes; //to control the difficulty, random if empty
    float spawnInterval => gameManager.spawnInterval;

    float spawnXDiversity = 100f;
    float distanceBetweenCustomers = 60f;
    float timeSinceLastSpawn;
    int customerGroupCount;

    public List<Customer> waiting = new List<Customer>();
    bool restaurantIsOpen => gameManager.dayTimer < gameManager.dayDuration;

    void Start()
    {
        gameManager =  GameManager.instance;
        timeSinceLastSpawn = spawnInterval;
    }

    void Update()
    {
        if (gameManager.gameState == GameManager.GameState.Tutorial && customerGroupCount == 0)
        {
            SpawnGroup();
        }

        if (gameManager.gameState == GameManager.GameState.Gameplay && restaurantIsOpen)
        {
            timeSinceLastSpawn += Time.deltaTime;
            if (timeSinceLastSpawn > spawnInterval && waiting.Count < maxCustomerWaiting)
            {
                SpawnGroup();
                timeSinceLastSpawn = 0f;
            }
        }        
    }

    public void SpawnGroup()
    {
        List<Table> availableTables = tableInfos.Where(t => !t.occupied).ToList();
        
        int groupSize = customerGroupCount < groupSizes.Count ? groupSizes[customerGroupCount] : GetRandomGroupSize();
        Vector2 groupSpawn = new Vector3(transform.position.x + Random.Range(-spawnXDiversity, spawnXDiversity), transform.position.y);
        Vector2 spawn = groupSpawn;

        Customer leader = null;
        for (int i = 0; i < groupSize; i++)
        {
            int r = Random.Range(0, clientsPrefabs.Count);            
            Customer customer = Instantiate(clientsPrefabs[r], spawn, Quaternion.identity, transform).GetComponent<Customer>();
            leader ??= customer;
            leader.group.Add(customer);
            customer.name = $"Customer {i + 1} - Group {customerGroupCount+1}";
            waiting.Add(customer);
            customer.emote.SetNumberTo(groupSize);
            spawn += distanceBetweenCustomers * Vector2.left;
        }
        foreach (Customer friend in leader.group)
            friend.group = leader.group;

        gameManager.PlaySFX(gameManager.doorBell);
        customerGroupCount++;

        int GetRandomGroupSize()
        {
            if (availableTables.Count != 0)
            {
                int min = availableTables.Min(p => p.places.Count);
                int max = availableTables.Max(p => p.places.Count) + 1;
                return Random.Range(min, max);
            }
            else
                return Random.Range(2, 4);
        }
    }

    //waiting line
    public void PlaceCustomers(Table table, List<Customer> group)
    {
        if (table.places.Count >= group.Count && !table.occupied)
        {
            foreach (Customer customer in group)
            {
                waiting.Remove(customer);
            }
            table.SitCustomers(group);
        }
    }    
}
