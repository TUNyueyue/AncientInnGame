using System;
using UnityEngine;
using static UnityEngine.ParticleSystem;


public class Guest : MonoBehaviour
{
    //数据Data
    public float moveSpeed = 5f;
    public float waitTime = 10f;
    public int influence = 10;
    public DishSO demand;
    Transform ExitTran;
    [HideInInspector] public Table sit;
    public IState CurrentState => stateMachine.CurrentState;



    //行为Behavior
    [HideInInspector] public GuestBubble bubble;
    [HideInInspector] public GuestTimer timer;
    [HideInInspector] public Animator animator;
    [HideInInspector] public GuestMove mover;
    public Action<int> OnCheckOut;
    public Action<int> OnRate;
    

    //逻辑Logic
    GuestStateMachine stateMachine;

    //接收器Input
    [HideInInspector]public GuestInput input;

    void Awake()
    {
        bubble = GetComponent<GuestBubble>();
        timer = GetComponent<GuestTimer>();
        animator = GetComponentInChildren<Animator>();
        mover = GetComponent<GuestMove>();
        stateMachine = new GuestStateMachine(this);
        input = GetComponent<GuestInput>();

    }
    //其实标准的模板应该在Update里面执行stateMachine.Excute
    //但我这个流程比较固定，所以不需要
    public void Init(Table table,Transform exitTran)
    {
        ExitTran = exitTran;
        sit = table;
        GuestMgr.instance.AddGuest(this);
        stateMachine.Initialize(stateMachine.walkState);
    }


    void Finish()
    {
        GuestMgr.instance.RemoveGuest(this);
        //删掉列表中的引用
        sit.Clear();
        animator.SetTrigger("leave");
        //清状态
        mover.Execute(ExitTran.position, moveSpeed, () => Destroy(gameObject));   
    }

    
    public void LeaveSeat()
    {
        Invoke(nameof(Finish), 3f);
    }

    public void CheckOut(int money)
    {
        //逻辑改为sit.init传入回调 + 爆金币
        sit.BurstCoin(OnCheckOut,money);
    }

    public void RateGood()
    {
        OnRate.Invoke(influence);
        GameStats.Instance.AddGoodRate();
        GameMgr.instance.playerView.PopGood();
    }

    public void RateBad()
    {
        OnRate.Invoke(-influence);
        GameStats.Instance.AddBadRate();
        GameMgr.instance.playerView.PopBad();
    }

    public void GetDish(DishSO dish)
    {
        
    }
}