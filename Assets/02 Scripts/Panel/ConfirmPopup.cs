using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Won
{
    public class ConfirmPopup : MonoBehaviour
    {
        [SerializeField] private Button _confirmButton;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private TextMeshProUGUI _text;

        [SerializeField] private AudioEventChannelSO _playChannel;

        [SerializeField] private AudioCueSO _buttonClickSO;
        [SerializeField] private AudioCueSO _sellSO;

        // 전달받은 함수(콜백)를 잠시 보관할 변수
        private Action _onConfirmCallback;

        private void Awake()
        {
            // 버튼에 함수 한 번만 연결해 두기
            _confirmButton.onClick.AddListener(OnConfirmClicked);
            _confirmButton.onClick.AddListener(() => _playChannel?.RaiseEvent(_sellSO));
            _cancelButton.onClick.AddListener(OnCancelClicked);
            _cancelButton.onClick.AddListener(() => _playChannel?.RaiseEvent(_buttonClickSO));
        }

        private void OnDestroy()
        {
            // 안전하게 연결 해제
            _confirmButton.onClick.RemoveAllListeners();
            _cancelButton.onClick.RemoveAllListeners();
        }

        /// <summary>
        /// 외부에서 팝업을 띄울 때 호출하는 함수
        /// </summary>
        /// <param name="message">화면에 보여줄 질문</param>
        /// <param name="onConfirm">확인 버튼을 누르면 실행될 함수</param>
        public void ShowPopup(string message, Action onConfirm)
        {
            _text.text = message;
            _onConfirmCallback = onConfirm; // 전달받은 행동 강령을 저장!

            gameObject.SetActive(true); // 팝업 켜기
        }

        // 확인 버튼 눌렀을 때
        private void OnConfirmClicked()
        {
            _onConfirmCallback?.Invoke(); // 저장해둔 행동 강령 실행!

            // 볼일 다 끝났으니 흔적 지우고 팝업 닫기
            _onConfirmCallback = null;
            gameObject.SetActive(false);
        }

        // 취소 버튼 눌렀을 때
        private void OnCancelClicked()
        {
            // 취소니까 함수 실행 안 하고, 변수만 비우고 창 닫기
            _onConfirmCallback = null;
            gameObject.SetActive(false);
        }
    }
}
