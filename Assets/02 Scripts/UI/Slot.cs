using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Won
{
    public class Slot : MonoBehaviour, IPointerClickHandler
    {
        private int _itemId;
        [SerializeField] private Image _icon;
        [SerializeField] private Image _highLighted;
        [SerializeField] private Image _locked;

        [SerializeField] private IntEventChannelSO _onSlotClicked;

        public void Init(int itemId, Sprite sprite)
        {
            _itemId = itemId;
            _icon.sprite = sprite;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _onSlotClicked?.RaiseEvent(_itemId);
        }

        public void SetHighLight(bool isHighLight) => _highLighted.gameObject.SetActive(isHighLight);
        public void SetLockUnlock(bool isUnlocked) => _locked.gameObject.SetActive(!isUnlocked);

    }
}