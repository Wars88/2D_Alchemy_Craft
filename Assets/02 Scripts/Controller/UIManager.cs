using UnityEngine;

namespace Won
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;

        [SerializeField] private GamePanel _gamePanel;
        [SerializeField] private SettingPopup _settingPopup;
        [SerializeField] private ConfirmPopup _confirmPopup;
        [SerializeField] private PopupUI _successPopup;
        [SerializeField] private PopupUI _failPopup;

        private void Awake()
        {
            Instance = this;
        }

        public void ShowPopup(ItemDataSO previousItem, ItemDataSO currentItem, bool isSuccess)
        {
            if (isSuccess)
            {
                _successPopup.SetUpPopupImage(previousItem, currentItem, isSuccess);
            }
            else
            {
                _failPopup.SetUpPopupImage(previousItem, currentItem, isSuccess);
            }
        }

        public void ShowSettingPopup()
        {
            _settingPopup.gameObject.SetActive(true);
        }

        public void HideSettingPopup()
        {
            _settingPopup.gameObject.SetActive(false);
        }

        public void ShowConfirmPopup(string message, System.Action onConfirm)
        {
            _confirmPopup.ShowPopup(message, onConfirm);
        }
    }
}