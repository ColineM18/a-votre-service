using UnityEngine;
using UnityEngine.InputSystem;
using static CharacterMovements;

[RequireComponent (typeof(CharacterMovements))]
public class PlayerController : MonoBehaviour
{
    public DishCarrier dishCarrier;
    CharacterMovements movements;
    Animator animator;

    void Start()
    {
        movements = GetComponent<CharacterMovements>();
        animator = GetComponent<Animator>();
        dishCarrier.animator = animator;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 moveDirection = context.ReadValue<Vector2>();
        movements.ChangeDirection(moveDirection);
    }
}
