using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovements : MonoBehaviour
{
    public float baseSpeed = 1f;
    public Gender gender;
    public bool move;

    [HideInInspector]
    public Animator animator;
    Rigidbody2D rb;
    Vector2 inputDirection;

    const float worldSpeedScale = 225f;
    float speed => baseSpeed * worldSpeedScale;

    public enum Gender
    {
        M = 0,  F = 1
    }
    public enum Direction
    {
        Up = 0, Down = 1, Right = 2, Left = 3
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        animator.SetInteger("gender", (int)gender);
    }

    void FixedUpdate()
    {
        if(move)
            Move();
    }

    public void Move()
    {
        animator.SetFloat("directionX", inputDirection.x);
        animator.SetFloat("directionY", inputDirection.y);

        Vector2 targetPos = rb.position + inputDirection * speed * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);

    }
    public void ChangeDirection(Vector2 moveDirection)
    {
        int horizontal = 0;
        int vertical = 0;
        Direction? direction = null;

        if (Mathf.Abs(moveDirection.x) > 0 || Mathf.Abs(moveDirection.y) > 0)
        {
            if (Mathf.Abs(moveDirection.x) > Mathf.Abs(moveDirection.y))
                direction = moveDirection.x > 0 ? Direction.Right : Direction.Left;
            else
                direction = moveDirection.y > 0 ? Direction.Up : Direction.Down;
        }

        switch (direction)
        {
            case Direction.Left:
                horizontal = -1;
                break;
            case Direction.Right:
                horizontal = 1;
                break;
            case Direction.Up:
                vertical = 1;
                break;
            case Direction.Down:
                vertical = -1;
                break;
        }
        inputDirection = new Vector2(horizontal, vertical);
    }

    public void CarryDishes()
    {
        animator.SetTrigger("carry");
    }
}