using UnityEngine;
using UnityEngine.Events;

public class Clickable : MonoBehaviour, IClickable
{
    public UnityEvent onClick;
    public bool clickable;

    public void OnClick()
    {
        if (clickable)
        {
            //Debug.Log(gameObject.name, gameObject);
            onClick.Invoke();
        }
           
    }

}

