using System.Collections.Generic;
using UnityEngine;

namespace Won
{
    [CreateAssetMenu(menuName = "Create CollectionData")]
    public class CollectionDataSO : ScriptableObject
    {
        [SerializeField] private List<CollectionEntry> _collectionEntryList = new();
        [SerializeField] private IntEventChannelSO _onUnlocked;
        
        private Dictionary<int, CollectionEntry> _collectionDictionary;

        public void Init()
        {
            if (_collectionDictionary != null) return;

            _collectionDictionary = new Dictionary<int, CollectionEntry>();
            foreach (var entry in _collectionEntryList)
            {
                if (entry.Item != null && !_collectionDictionary.ContainsKey(entry.Item.ItemID))
                {
                    _collectionDictionary.Add(entry.Item.ItemID, entry);
                }
            }
        }

        public void UnlockItem(ItemDataSO itemData)
        {
            Init(); 

            if (_collectionDictionary.TryGetValue(itemData.ItemID, out var entry))
            {
                if (!entry.IsUnlocked)
                {
                    entry.IsUnlocked = true;
                    _onUnlocked?.RaiseEvent(itemData.ItemID);
                }
            }
        }

        public bool IsUnlocked(int id)
        {
            Init();
            
            if (_collectionDictionary.TryGetValue(id, out var entry))
            {
                return entry.IsUnlocked;
            }
            return false;
        }
    }

    [System.Serializable]
    public class CollectionEntry
    {
        public ItemDataSO Item;
        public bool IsUnlocked;
    }

}