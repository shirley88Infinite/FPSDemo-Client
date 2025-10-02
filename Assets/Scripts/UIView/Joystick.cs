using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Joystick : MonoBehaviour, IDragHandler, IEndDragHandler
{
   public RectTransform bg;
   public RectTransform handle;
    public float maxDistance = 100f;

    private Vector2 inputVector;
    public float Horizontal => inputVector.x;
    public float Vertical => inputVector.y;
    public Vector2 Direction => inputVector;

    //internal Action<Vector2> Motion;
   
    void Start()
    {
        //bg = this.transform.GetComponent<RectTransform>();
        //Debug.Log(transform.name);
        //handle = transform.Find("joystickknob").GetComponent<RectTransform>();
    }
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(bg, eventData.position, eventData.pressEventCamera, out pos);
        pos = Vector2.ClampMagnitude(pos, maxDistance);
        handle.anchoredPosition = pos;
        inputVector = pos / maxDistance;
        Debug.Log(inputVector);
    }

     public void OnEndDrag(PointerEventData eventData)
    {
        handle.anchoredPosition = Vector2.zero;
        inputVector = Vector2.zero;
    }
}