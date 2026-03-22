using UnityEngine;
using UnityEngine.UI;
using Won;

namespace Won
{
    public class SettingPopup : MonoBehaviour
    {
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Slider _bgmSlider;
        [SerializeField] private Button _closeButton;

        [SerializeField] private FloatEventChannelSO _onSFXChanged;
        [SerializeField] private FloatEventChannelSO _onBGMChanged;

        [SerializeField] private AudioEventChannelSO _playChannel;
        [SerializeField] private AudioCueSO _clickSO;

        private void Awake()
        {
            _closeButton.onClick.AddListener(() => gameObject.SetActive(false));
            _closeButton.onClick.AddListener(() => _playChannel?.RaiseEvent(_clickSO));
            _sfxSlider.onValueChanged.AddListener(v => _onSFXChanged?.RaiseEvent(v));
            _bgmSlider.onValueChanged.AddListener(v => _onBGMChanged?.RaiseEvent(v));
        }

        private void OnDestroy()
        {
            _closeButton.onClick.RemoveAllListeners();
            _sfxSlider.onValueChanged.RemoveAllListeners();
            _bgmSlider.onValueChanged.RemoveAllListeners();
        }
    }
}