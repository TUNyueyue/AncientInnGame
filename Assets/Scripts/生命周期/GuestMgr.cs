using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuestMgr : MonoBehaviour
{
    public static GuestMgr instance;
    List<Guest> guests;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        guests = new List<Guest>();
    }

    public void AddGuest(Guest guest)
    { 
        guests.Add(guest);
    }

    public void RemoveGuest(Guest guest)
    { 
        guests.Remove(guest);
    }

    public Guest GetFirstSpareGuest()
    {

        foreach (Guest guest in guests)
        {
            Debug.Log($"Guest {guest.name} µ±Ç°×´Ì¬: {guest.CurrentState?.GetType().Name}");
            if (guest.CurrentState is OrderState)
            { 
                return guest;
            }

        }
        return null;
    }


}
