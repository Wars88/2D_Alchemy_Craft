using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Won
{
    /// <summary>
    /// UI Element 레이어: 자기 비주얼 + 입력 감지만.
    /// 로직 판단 절대 안 함. 부모(Panel)에게 C# event로 알림만.
    /// </summary>
    public class CraftButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Image _buttonImage;

        public event Action OnPressDown;
        public event Action OnPressUp;

        private void Awake()
        {
            if (_buttonImage == null)
                _buttonImage = GetComponent<Image>();
        }

        public bool Interactable { get; set; } = true;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!Interactable) return;

            _buttonImage.color = Color.gray;
            OnPressDown?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!Interactable) return;

            _buttonImage.color = Color.white;
            OnPressUp?.Invoke();
        }
    }
}