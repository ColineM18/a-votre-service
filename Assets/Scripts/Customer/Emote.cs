using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Emote : MonoBehaviour
{
    public List<Sprite> bubbles;
    public SpriteRenderer bubble;
    public SpriteRenderer food;
    public TextMeshPro text1;
    public TextMeshPro text2;

    public new Collider2D collider;

    enum EmoteSprite
    {
        Empty = 0,
        Waiting = 1,
        Calling = 2,
        Happy = 3,
        Sad = 4,
        X = 5,
    }

    public void SetNumberTo(int groupSize)
    {
        text1.text = groupSize.ToString();
        text2.text = groupSize.ToString();
    }

    public void RequestTable()
    {
        SetSprite(EmoteSprite.Empty);
        bubble.enabled = true;
        text1.gameObject.SetActive(true);
        collider.enabled = true;
    }

    void SetSprite(EmoteSprite sprite)
    {
        text1.gameObject.SetActive(false);
        bubble.enabled = true;
        collider.enabled = true;
        bubble.sprite = bubbles[(int)sprite];
    }

    public void Waiting()
    {
        SetSprite(EmoteSprite.Waiting);
    }

    public void CallServer()
    {
        SetSprite(EmoteSprite.Calling);
    } 

    public void ShowMeal(DishDatabase.DishData pendingMeal)
    {
        SetSprite(EmoteSprite.Empty);
        food.enabled = true;
        food.sprite = pendingMeal.food;
    }

    public void RemindRequest(Customer.State customerState, bool playerNear)
    {
        switch (customerState)
        {
            case Customer.State.WaitingForFood:
                RemindRequest(playerNear);
                break;
        }
    }

    public void RemindRequest(bool playerNear)
    {
        if (playerNear)
        {
            SetSprite(EmoteSprite.Empty);
            food.enabled = true;
        }
        else
        {
            Clear();
        }
    }

    public void Happy()
    {
        SetSprite(EmoteSprite.Happy);
    }

    public void Sad()
    {
        SetSprite(EmoteSprite.Sad);
    }

    public void Refuse()
    {
        Clear();
        SetSprite(EmoteSprite.X);
        GameManager.instance.PlaySFX(GameManager.instance.error);
    }

    public void Clear()
    {
        SetSprite(EmoteSprite.Empty);
        bubble.enabled = false;
        food.enabled = false;
        text1.gameObject.SetActive(false);
        collider.enabled = false;
    }
    public IEnumerator Mood(bool happy, Customer.State state)
    {
        if (happy)
        {
            Happy();
        }
        else
        {
            Sad();
        }
        yield return new WaitForSeconds(2f);
        if (state == Customer.State.WaitingToOrder)
            CallServer();
        else
            Clear();
    }
}
