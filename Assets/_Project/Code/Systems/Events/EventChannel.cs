using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Pool;

[CreateAssetMenu(fileName = "EventChannel", menuName = "Events/Event Channel")]
public class EventChannel : ScriptableObject
{
    private const int MaxDispatchDepth = 8;
    private static long _keyCounter;

    private ulong _key;
    public ulong Key
    {
        get
        {
            return _key;
        }
    }

    private readonly HashSet<EventListener> _listeners = new HashSet<EventListener>();
    private int _dispatchDepth;

    private void OnEnable()
    {
        if (_key == 0)
        {
            _key = (ulong)Interlocked.Increment(ref _keyCounter);
        }
        _listeners.Clear();
        _dispatchDepth = 0;
    }

    internal void Raise(EventPayload payload)
    {
        if (_dispatchDepth >= MaxDispatchDepth)
        {
            Debug.LogError($"[EventChannel] '{name}' exceeded the maximum dispatch depth. Check for an event loop.", this);
            return;
        }

        List<EventListener> snapshot = ListPool<EventListener>.Get();
        _dispatchDepth++;

        try
        {
            snapshot.AddRange(_listeners);

            foreach (EventListener listener in snapshot)
            {
                if (!_listeners.Contains(listener))
                {
                    continue;
                }

                try
                {
                    listener.Handle(payload);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, this);
                }
            }
        }
        finally
        {
            _dispatchDepth--;
            ListPool<EventListener>.Release(snapshot);
        }
    }

    internal void Register(EventListener listener)
    {
        _listeners.Add(listener);
    }

    internal void Unregister(EventListener listener)
    {
        _listeners.Remove(listener);
    }

#if UNITY_EDITOR
    private void OnDisable()
    {
        _listeners.Clear();
        _dispatchDepth = 0;
    }
#endif
}