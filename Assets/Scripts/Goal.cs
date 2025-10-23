using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Goal : MonoBehaviour
{
    public EventTrigger.TriggerEvent goalTrigger;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Ball ball = collision.gameObject.GetComponent<Ball>();
        {
            BaseEventData eventData = new BaseEventData(EventSystem.current);
            this.goalTrigger.Invoke(eventData);
        }
    }
}
