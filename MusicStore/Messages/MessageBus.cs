using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace MusicStore.Messages;

public static class MessageBus
{
    private static readonly ConcurrentDictionary<Type, List<Delegate>> _subscribers = new();
    private static readonly ConcurrentDictionary<Type, Delegate> _requestHandlers = new();

    public static void Subscribe<T>(Action<T> handler)
    {
        List<Delegate> list = _subscribers.GetOrAdd(typeof(T), _ => []);
        lock (list)
        {
            list.Add(handler);
        }
    }

    public static void Send<T>(T message) {
        if (!_subscribers.TryGetValue(typeof(T), out List<Delegate>? list)) {
            return;
        }

        Delegate[] copy;
        lock (list)
        {
            copy = list.ToArray();
        }

        foreach (Delegate d in copy)
        {
            try
            {
                ((Action<T>)d)(message);
            }
            catch
            {
                // swallow handler exceptions to avoid breaking sender
            }
        }
    }

    public static void RegisterRequestHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
    {
        _requestHandlers[typeof(TRequest)] = handler;
    }

    public static void UnregisterRequestHandler<TRequest>()
    {
        _requestHandlers.TryRemove(typeof(TRequest), out _);
    }

    public static TResponse? SendRequest<TRequest, TResponse>(TRequest request)
    {
        if (_requestHandlers.TryGetValue(typeof(TRequest), out var del) && del is Func<TRequest, TResponse> handler)
        {
            try
            {
                return handler(request);
            }
            catch
            {
                return default;
            }
        }

        return default;
    }
}
