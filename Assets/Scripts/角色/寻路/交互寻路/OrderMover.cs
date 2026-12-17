using UnityEngine;

public class OrderMover : InteractMover
{
    [SerializeField]Chef chef;

    protected override void OnInteract(GameObject target)
    {
        Guest guest = target.GetComponent<Guest>();
        if (guest != null)
        {
            // 移动到客人桌子的对面，完成后处理订单
            //mover.MoveTo(guest.sit.opposite.position, () => chef.OnGetOrder(guest));
        }
    }

   
}