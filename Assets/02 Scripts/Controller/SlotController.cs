using System.Collections.Generic;
using UnityEngine;
using static Won.Constants;

namespace Won
{
    public class SlotController : MonoBehaviour
    {
        private int _currentSelectedId = -1; // 현재 선택된 아이템의 ID를 기억 (없으면 -1)

        private Dictionary<int, Slot> _slotDictionary = new Dictionary<int, Slot>();

        [Header("이벤트 채널")]
        [SerializeField] private IntEventChannelSO _onSlotClicked;
        [SerializeField] private IntEventChannelSO _onUnlocked;

        [Header("아이템")]
        [SerializeField] private ItemDatabase _itemDatabase;
        [SerializeField] private CollectionDataSO _collectionData;
        
        [Header("슬롯 관련")]
        [SerializeField] private GameObject _slotPrefab;
        [SerializeField] private Transform _slotsParent;

        private void Start()
        {
            //InitSlots();

            _onUnlocked?.Subscribe(UnlockSlotVisual, SlotControllerName);
            _onSlotClicked?.Subscribe(SlotSelect , SlotControllerName);
        }

        private void OnDestroy()
        {
            _onUnlocked?.Unsubscribe(UnlockSlotVisual, SlotControllerName);
            _onSlotClicked?.Unsubscribe(SlotSelect, SlotControllerName);
        }

        // private void InitSlots()
        // {
        //     var allItems = _itemDatabase.GetAllItems();

        //     foreach (var itemData in allItems)
        //     {
        //         var newGO = Instantiate(_slotPrefab, _slotsParent);
        //         var slot = newGO.GetComponent<Slot>();
                
        //         slot.Init(itemData.ItemID, itemData.Icon);
                
        //         bool isUnlocked = _collectionData.IsUnlocked(itemData.ItemID);
        //         slot.SetLockUnlock(isUnlocked);

        //         if (!_slotDictionary.ContainsKey(itemData.ItemID))
        //         {
        //             _slotDictionary.Add(itemData.ItemID, slot);
        //         }
        //     }
        // }

        private void SlotSelect(int itemId)
        {
            // 1. 이전에 선택된 슬롯이 있다면 하이라이트 해제
            if (_currentSelectedId != -1 && _slotDictionary.ContainsKey(_currentSelectedId))
            {
                _slotDictionary[_currentSelectedId].SetHighLight(false);
            }

            // 3. 새로운 슬롯 하이라이트 및 데이터 처리
            var itemData = _itemDatabase.GetItemDataById(itemId);
            if (itemData != null)
            {
                _currentSelectedId = itemId; 
                _slotDictionary[itemId].SetHighLight(true);
                
                Debug.Log($"선택된 아이템: {itemData.ItemName}");
                // _detailPopup.Open(itemData); // 정보창 열기
            }
        }

        public void UnlockSlotVisual(int itemId)
        {
            if (_slotDictionary.TryGetValue(itemId, out var targetSlot))
            {
                targetSlot.SetLockUnlock(true);
            }
        }
    }
}