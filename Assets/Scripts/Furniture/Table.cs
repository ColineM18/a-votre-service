using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Table : MonoBehaviour
{
    public List<Place> places;
    public bool occupied;
    public int number;

    public bool clean;

    GameManager gameManager;

    [Serializable]
    public class Place
    {
        public TableSet foodSpot;
        public Collider2D stool;
        public CharacterMovements.Direction direction;
        public Customer customer;
    }

    public void Select()
    {
        gameManager ??= GameManager.instance;
        if (gameManager.selectedCustomers != null && gameManager.selectedCustomers.Count > 0)
            gameManager.customerSpawner.PlaceCustomers(this, gameManager.selectedCustomers);
        gameManager.selectedCustomers = null;
    }

    public void SitCustomers(List<Customer> customers)
    {
        for(int i = 0; i < places.Count; i++)
        {
            if (customers.Count <= i) break;

            Customer customer = customers[i];
            Place spot = places[i];
            customer.transform.position = spot.stool.transform.position;
            spot.customer = customer;
            spot.stool.enabled = true;
            spot.foodSpot.transform.GetComponent<Clickable>().clickable = true;
            spot.foodSpot.occupant = customer;

            customer.Sit(spot);
        }
        occupied = true;
        transform.GetComponent<Clickable>().clickable = false;

        gameManager.ChooseMeal(customers);
    }

    public void FreeTable()
    {
        for (int i = 0; i < places.Count; i++)
        {
            places[i].customer.Leave();
            places[i].customer = null;
            places[i].stool.enabled = false;
        }
        transform.GetComponent<Clickable>().clickable = true;
        occupied = false;
    }
    
    public void Cleaning()
    {
        clean = true;
        foreach (Place place in places)
        {
            clean &= place.foodSpot.dish == null;
        }
    }

    public void ReadyForNextMeal()
    {
        if (clean && occupied)
            gameManager.ChooseMeal(places[0].customer.group);
    }
}

