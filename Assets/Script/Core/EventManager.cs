using UnityEngine;
using System;

public class EventManager : SingletonBase<EventManager>
{
    public BattleEvent battleEvent;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        battleEvent = new BattleEvent();
    }
}
