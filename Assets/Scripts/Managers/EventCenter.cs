using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public static class EventName
{
    public const string EnemyDie = "EnemyDie"; // 敌人死亡事件
    public const string PlayerDie = "PlayerDie"; // 玩家死亡事件
}


public class EventCenter 
    // Start is called before the first frame update
   {
    // 单例实例
    private static EventCenter instance;
    private static readonly object lockObject = new object();

    // 事件字典，用于存储事件及其对应的委托列表
     private Dictionary<string, Delegate> eventDictionary = new Dictionary<string, Delegate>();

   

    // 私有构造函数确保单例模式
    private EventCenter()
    {
        eventDictionary = new Dictionary<string, Delegate>();
    }

    // 线程安全的单例访问器
    public static EventCenter Instance
    {
        get
        {
            if (instance == null)
            {
                lock (lockObject)
                {
                    if (instance == null)
                    {
                        instance = new EventCenter();
                    }
                }
            }
            return instance;
        }
    }

    // 添加事件监听
    public void AddListener<T>(string eventName, Action<T> callback)
    {
        if (!eventDictionary.ContainsKey(eventName))
        {
            eventDictionary[eventName] = null;
        }
        eventDictionary[eventName] = Delegate.Combine(eventDictionary[eventName], callback);
    }

    // 移除事件监听
    public void RemoveListener<T>(string eventName, Action<T> callback)
    {
        lock (lockObject)
        {
            if (eventDictionary.ContainsKey(eventName))
            {
                eventDictionary[eventName] = Delegate.Remove(eventDictionary[eventName], callback);
            }
        }
    }

    // 触发事件
   public void TriggerEvent<T>(string eventName, T arg)
    {
        if (eventDictionary.ContainsKey(eventName))
        {
            var handler = eventDictionary[eventName] as Action<T>;
            handler?.Invoke(arg);
        }
    }

    // 清除所有事件
    public void ClearEvents()
    {
        lock (lockObject)
        {
            eventDictionary.Clear();
        }
    }
}
