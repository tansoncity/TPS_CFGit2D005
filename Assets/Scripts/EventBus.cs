using UnityEngine;
using System.Collections.Generic;

public interface IEventMessage
{
}

public class EventBus
{
    private static Dictionary<System.Type, System.Action<IEventMessage>> _subscribers = new();

    public static void Subscribe<T>(System.Action<T> callback) where T : IEventMessage 
        => _subscribers[typeof(T)] += callback as System.Action<IEventMessage>;

    public static void Unsubscribe<T>(System.Action<T> callback) where T : IEventMessage 
        => _subscribers[typeof(T)] -= callback as System.Action<IEventMessage>;

    public static void Publish<T>(T message) where T : IEventMessage
    {
        if (_subscribers.TryGetValue(typeof(T), out System.Action<IEventMessage> callback))
        {
            callback(message);
        }
    }
}
