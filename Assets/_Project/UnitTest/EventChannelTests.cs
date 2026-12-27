using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TestTools;

public class EventChannelTests
{
    private EventChannel _channel;
    private int _callCount;

    [SetUp]
    public void SetUp()
    {
        _channel = ScriptableObject.CreateInstance<EventChannel>();
        _callCount = 0;
    }

    [TearDown]
    public void TearDown()
    {
        UnityEngine.Object.DestroyImmediate(_channel);
    }

    [Test]
    public void FailingListener_DoesNotStopOthers()
    {
        CreateFailingListener().Register();
        CreateFailingListener().Register();

        // Raise twice, to check the channel still works after a failure
        for (int i = 0; i < 4; i++)
        {
            LogAssert.Expect(LogType.Exception, "InvalidOperationException: Test failure");
        }

        EventDispatcher.Raise(_channel);
        EventDispatcher.Raise(_channel);

        Assert.AreEqual(4, _callCount);
    }

    private EventListener CreateFailingListener()
    {
        UnityEvent<EventPayload> response = new UnityEvent<EventPayload>();
        response.AddListener(CountAndFail);

        EventListener listener = new EventListener();
        SetPrivateField(listener, "_channel", _channel);
        SetPrivateField(listener, "_response", response);
        return listener;
    }

    private void CountAndFail(EventPayload payload)
    {
        _callCount++;
        throw new InvalidOperationException("Test failure");
    }

    private void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}