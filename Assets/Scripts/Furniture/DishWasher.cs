using UnityEngine;

public class DishWasher : MonoBehaviour
{
    GameManager gameManager;
    PlayerController player;
    bool playerIn;


    void Start()
    {
        gameManager = GameManager.instance;
        player = gameManager.player;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            playerIn = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            playerIn = false;
        }
    }
    public void ThrowDish()
    {
        if(!playerIn)
            Debug.Log("Trop loin pour interagir");
        else if (playerIn && player.dishCarrier.dishCount > 0)
        {
            player.dishCarrier.CleanDishes();
            gameManager.PlaySFX(gameManager.wash);
        }
    }
}

