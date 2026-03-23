using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClickManager : MonoBehaviour
{
    public void OnClick(InputAction.CallbackContext context)
    {
        if(!context.performed)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(mousePosition);

        RaycastHit2D[] hits = Physics2D.RaycastAll(worldPoint, Vector2.zero);

        if (hits.Length == 0) return;

        var topHit = hits.Select(h => h.collider.GetComponent<Clickable>())
        .Where(c => c != null && c.clickable).OrderByDescending(c =>
        {
            var sr = c.GetComponent<SpriteRenderer>();
            return sr != null ? sr.sortingOrder : c.transform.position.z;
        })
        .FirstOrDefault();

        IClickable clickable = topHit?.GetComponent<IClickable>();
        if (clickable != null)
            clickable.OnClick();
    }
}

public interface IClickable
{
    void OnClick();
}