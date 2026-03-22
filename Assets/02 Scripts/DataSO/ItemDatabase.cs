using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Won
{
    [CreateAssetMenu(menuName = "Create ItemDatabase")]
    public class ItemDatabase : ScriptableObject
    {
        [SerializeField] private List<ItemDataSO> _itemDataList = new();

        private Dictionary<int, ItemDataSO> _itemDictionary;

        public void Init()
        {
            if (_itemDictionary != null) return;

            _itemDataList = _itemDataList.OrderBy(item => item.ItemID).ToList();

            _itemDictionary = new Dictionary<int, ItemDataSO>();
            foreach (var item in _itemDataList)
            {
                if (!_itemDictionary.ContainsKey(item.ItemID))
                    _itemDictionary.Add(item.ItemID, item);
            }
        }

        public ItemDataSO GetItemDataById(int id)
        {
            Init(); 
            return _itemDictionary.TryGetValue(id, out var item) ? item : null;
        }

        public List<ItemDataSO> GetAllItems() => _itemDataList;
        public int ItemDataCount => _itemDataList.Count;
    }
}