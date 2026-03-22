using System;
using System.Collections.Generic;
using UnityEngine;

namespace Won
{
    [CreateAssetMenu(menuName = "Events/Void Event Channel")]
    public class VoidEventChannelSO : ScriptableObject
    {
        [Header("Debug: Active Subscribers")]
        public List<string> EventList = new();
        private Action _onEventRaised;

        public void RaiseEvent()
        {
            _onEventRaised?.Invoke();
        }

        public void Subscribe(Action action, string listenerName)
        {
            _onEventRaised += action;
            if (!EventList.Contains(listenerName)) EventList.Add(listenerName);
        }

        public void Unsubscribe(Action action, string listenerName)
        {
            _onEventRaised -= action;
            EventList.Remove(listenerName);
        }
    }
}