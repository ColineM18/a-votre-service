using Unity.VisualScripting;
using UnityEngine;

public class Dish : MonoBehaviour
{
    public DishDatabase.DishData infos;
    public bool plateEmpty;
    public SpriteRenderer plate;
    public SpriteRenderer food;
    public float maxWarmness = 100f;
    public float warmness;

    public TableSet tableSet;
    DishDatabase db;

    public enum PlateType
    {
        Bowl, Plate
    }

    void Start()
    {
        if (transform.parent != null && transform.parent.TryGetComponent(out TableSet tableSet))
            this.tableSet = tableSet;
        else
            Debug.LogError($"Dish should be be under a parent with the \"TableSet.\" component", gameObject);
    }

    void Update()
    {
        warmness -= Time.deltaTime;
    }

    public void SetDish(DishDatabase.DishData dishData)
    {
        db ??= GameManager.instance.dishDatabase;
        plate.sprite = dishData.plateType == Dish.PlateType.Plate ? db.emptyPlate : db.emptyBowl;
        food.sprite = dishData.dish;
        infos = dishData;

        warmness = maxWarmness;
    }

    public void Pick()
    {
        if(tableSet)
            tableSet.RemoveDish();
    }
}
