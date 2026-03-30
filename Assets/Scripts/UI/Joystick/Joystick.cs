using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Joystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField]
    private Image background;

    [SerializeField]
    private Image handler;

    private float joystickRadius;

    private Vector2 touchPosition;

    private Vector2 moveDir;

    public Vector2 MoveDir => moveDir;

    private void Start()
    {
        joystickRadius = background.gameObject.GetComponent<RectTransform>().sizeDelta.y / 2;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        background.transform.position = eventData.position;
        handler.transform.position = eventData.position;

        touchPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 touchDir = eventData.position - touchPosition;

        float moveDistance = Mathf.Min(touchDir.magnitude, joystickRadius);

        moveDir = touchDir.normalized * (moveDistance / joystickRadius);
        Vector2 newPosition = touchPosition + moveDir * moveDistance;

        handler.transform.position = newPosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        handler.transform.position = touchPosition;
        moveDir = Vector2.zero;
    }
}
