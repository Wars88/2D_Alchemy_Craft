// RuntimeDataSO.cs
using System;
using UnityEngine;

namespace Won
{
    [CreateAssetMenu(menuName = "Data/Runtime Data")]
    public class RuntimeDataSO : ScriptableObject
    {
        // 데이터가 변했을 때 외칠 C# 이벤트
        public Action OnDataChanged;

        [Header("현재 상태")]
        [SerializeField] private int _currentItemId;
        public int CurrentItemId
        {
            get => _currentItemId;
            set
            {
                if (_currentItemId == value) return;
                _currentItemId = value;
                OnDataChanged?.Invoke(); // 아이템이 바뀌면 알림!
            }
        }

        [SerializeField] private int _coin;
        public int Coin
        {
            get => _coin;
            set
            {
                if (_coin == value) return;
                _coin = value;
                OnDataChanged?.Invoke(); // 돈이 바뀌면 알림!
            }
        }
    }
}
