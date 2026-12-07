using UnityEngine;
using System.Collections.Generic;

public interface IEventMessage
{
}

public class EventBus
{
    private static readonly Dictionary<System.Type, System.Action<IEventMessage>> 
        _subscribers = new();

    public static void Subscribe<T>(System.Action<T> callback) where T : IEventMessage 
    { 
        var key = typeof(T);
        var action = callback as System.Action<IEventMessage>;
        if (_subscribers.ContainsKey(key))
        {
            _subscribers[key] += action;
        }
        else
        {
            _subscribers[key] = action;
        }
    }
    
    public static void Unsubscribe<T>(System.Action<T> callback) where T : IEventMessage 
    {
        var type = typeof(T);
        if (_subscribers.ContainsKey(type))
        {
            _subscribers[typeof(T)] -= callback as System.Action<IEventMessage>;
        }
    }

    public static void Publish<T>(T message) where T : IEventMessage
    {
        if (_subscribers.TryGetValue(typeof(T), out System.Action<IEventMessage> callback))
        {
            callback(message);
        }
    }
}
