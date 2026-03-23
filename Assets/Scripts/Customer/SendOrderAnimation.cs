using UnityEngine;

public class SendOrderAnimation : MonoBehaviour // feedback UI
{
    public SpriteRenderer food;
    public SpriteRenderer plate;
    public AnimationCurve speedCurve;
    public AnimationCurve movementCurve;
    public float baseSpeed;

    DishDatabase.DishData infos;
    TableSet tableSet;

    Vector2 startPosition;
    Vector2 targetPosition;

    float totalDistance;
    float distance;
    float speed;

    public void StartAnimation(Vector2 cookPosition, DishDatabase.DishData dish, TableSet table)
    {
        startPosition = transform.position;
        targetPosition = cookPosition;
        totalDistance = Vector2.Distance(startPosition, targetPosition);

        infos = dish;
        tableSet = table;
        food.sprite = dish.food;
    }

    void Update()
    {
        if (totalDistance > 0)
        {
            distance = Vector2.Distance(transform.position, targetPosition);

            MoveAnimation();
            if (distance < 100f)
            {
                GameManager.instance.cook.RequestDish(infos, tableSet);
                Destroy(gameObject);
            }
        }        
    }

    void MoveAnimation()
    {
        speed = baseSpeed * speedCurve.Evaluate(distance / totalDistance);

        float curveModifier = movementCurve.Evaluate(Mathf.Min(transform.position.y, targetPosition.x)/ Mathf.Max(transform.position.y, targetPosition.x));
        //curveModifier *= targetPosition.x > transform.position.x ? -1 : 1;

        Vector2 modifiedTarget = new Vector3(Mathf.Lerp(transform.position.x, targetPosition.x, curveModifier), targetPosition.y);

        transform.position = Vector2.MoveTowards(transform.position, modifiedTarget, speed * Time.deltaTime);
    }
}
