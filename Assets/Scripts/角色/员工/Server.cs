using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Server : MonoBehaviour
{
    [SerializeField] Chef chef;
    [SerializeField] Transform stand;
    PathMover mover;


    void Awake()
    {
        mover = GetComponent<PathMover>();
    }

    void Start()
    {
        StartCoroutine(Loop());
    }
    IEnumerator Loop()
    {
        while (true)
        {
            bool success = Execute();
            if (success)
            {
                yield return new WaitUntil(() => !mover.isMoving);
            }
            else
            {
                yield return new WaitForSeconds(2f);
                mover.MoveTo(stand.position);
            }

        } 
       
    }



    bool Execute()
    {
        Guest guest = GuestMgr.instance.GetFirstSpareGuest();
        if (guest == null)
        {
            return false;
        }

        //mover.MoveTo(guest.sit.opposite.position, () => chef.OnGetOrder(guest));
        return true;


    }



}
