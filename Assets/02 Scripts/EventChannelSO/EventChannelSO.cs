using System;
using System.Collections.Generic;
using UnityEngine;

namespace Won
{
    public abstract class EventChannelSO<T> : ScriptableObject
    {
        // 등록된 이벤트 확인용
        [Header("Debug: Active Subscribers")]
        public List<string> EventList = new();
        private Action<T> _onEventRaised;

        public void RaiseEvent(T value)
        {
            _onEventRaised?.Invoke(value);
        }

        public void Subscribe(Action<T> action, string listenerName)
        {
            _onEventRaised += action;
            if (!EventList.Contains(listenerName)) EventList.Add(listenerName);
        }

        public void Unsubscribe(Action<T> action, string listenerName)
        {
            _onEventRaised -= action;
            EventList.Remove(listenerName);
        }
    }

    [CreateAssetMenu(menuName = "Events/Int Event Channel")]
    public class IntEventChannelSO : EventChannelSO<int> { }

    [CreateAssetMenu(menuName = "Events/CollectionEntry Event Channel")]
    public class CollectionEntryEventChannelSO : EventChannelSO<CollectionEntry> { }

    [CreateAssetMenu(menuName = "Events/ItemData Event Channel")]
    public class ItemDataEventChannelSO : EventChannelSO<ItemDataSO> { }

}