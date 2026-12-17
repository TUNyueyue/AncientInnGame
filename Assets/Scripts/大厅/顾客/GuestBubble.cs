using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuestBubble : MonoBehaviour
{
    [SerializeField] GameObject[] bubbles;

    void Start()
    {
        //ClearBubbles();
    }

   public void Order(DishSO order)
    {
        ClearBubbles();
        bubbles[0].SetActive(true);
        bubbles[0].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = order.icon;
    }

    public void Happy()
    {
        ClearBubbles();
        bubbles[1].SetActive(true);
    }

    public void Silent()
    {
        ClearBubbles();
        bubbles[2].SetActive(true);
    }

    public void Angry()
    {
        ClearBubbles();
        bubbles[3].SetActive(true);
    }
    void ClearBubbles()
    {
        for (int i = 0; i < bubbles.Length; i++)
        {
            bubbles[i].gameObject.SetActive(false);
        }

    }
}
