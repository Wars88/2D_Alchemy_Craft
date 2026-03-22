using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Won.Constants;

namespace Won
{
    /// <summary>
    /// Panel 레이어: 자식 UI 관리 + 이벤트 중계 + 비주얼 로직.
    /// - 자식 UI Element는 직접 참조 (C# event로 수신)
    /// - Controller와는 SO EventChannel로만 통신
    /// - 게임 로직 판단 안 함 (판정, 확률 등은 Controller 역할)
    /// </summary>
    public class GamePanel : BasePanel
    {
        [Header("자식 UI 요소")]
        [SerializeField] private CraftButton _craftButton;
        [SerializeField] private Button _settingButton;
        [SerializeField] private Button _sellButton;
        [SerializeField] private TextMeshProUGUI _rankText;
        [SerializeField] private TextMeshProUGUI _goldText;
        [SerializeField] private RectTransform _bar;
        [SerializeField] private RectTransform _successZone;
        [SerializeField] private RectTransform _indicator;
        
        [SerializeField] private AudioEventChannelSO _playChannel;

        [SerializeField] private AudioCueSO _buttonClickSO;


        public event Action OnCraftStart;
        public event Action OnSell;
        public event Action<bool> OnCraftEnd;

        private Vector2 _successZoneRange; // 성공존의 X 범위 (minX, maxX)
        private bool _isCrafting;
        private bool _isLocked;
        private bool _canAfford;

        private void Awake()
        {
            _craftButton.OnPressDown += HandleCraftPressDown;
            _craftButton.OnPressUp += HandleCraftPressUp;
            _sellButton.onClick.AddListener(() => OnSell?.Invoke());
            _settingButton.onClick.AddListener(() => UIManager.Instance.ShowSettingPopup());
            _settingButton.onClick.AddListener(() => _playChannel?.RaiseEvent(_buttonClickSO));
        }

        private void OnDestroy()
        {
            _craftButton.OnPressDown -= HandleCraftPressDown;
            _craftButton.OnPressUp -= HandleCraftPressUp;
            _sellButton.onClick.RemoveAllListeners();
            _settingButton.onClick.RemoveAllListeners();
        }


        public void SetCraftButtonInteractable(bool canAfford)
        {
            // 중복 실행 방지
            if (_canAfford == canAfford) return;

            _canAfford = canAfford;

            // 크래프트 버튼 내부의 작동 상태 비활성화 (클릭 무시)
            _craftButton.Interactable = canAfford;

            // 시각적 상태 업데이트
            _craftButton.GetComponent<Image>().color = canAfford ? Color.white : Color.gray;
        }

        private void HandleCraftPressDown()
        {
            if (_isLocked || !_canAfford) return;
            _isCrafting = true;

            OnCraftStart?.Invoke();
        }

        private void HandleCraftPressUp()
        {
            if (!_isCrafting) return;

            _isCrafting = false;
            _isLocked = true;

            if (_indicator.anchoredPosition.x >= _successZoneRange.x && _indicator.anchoredPosition.x <= _successZoneRange.y)
            {
                OnCraftEnd?.Invoke(true);
            }
            else
            {
                OnCraftEnd?.Invoke(false);
            }
        }

        public void SetSuccessZone(float center)
        {
            float currentBarWidth = _bar.rect.width;
            float minX = -currentBarWidth * 0.5f;
            float maxX = currentBarWidth * 0.5f;
            float halfWidth = _successZone.rect.width * 0.5f;

            float actualCenter = Mathf.Lerp(minX, maxX, center);
            
            // 바깥으로 나가지 않게 제한
            actualCenter = Mathf.Clamp(actualCenter, minX + halfWidth, maxX - halfWidth);
            
            _successZoneRange = new Vector2(actualCenter - halfWidth, actualCenter + halfWidth);
            _successZone.anchoredPosition = new Vector2(actualCenter, _successZone.anchoredPosition.y);
        }

        public void UpdateIndicatorPosition(float progress)
        {
            float currentBarWidth = _bar.rect.width;
            float minX = -currentBarWidth * 0.5f;
            float maxX = currentBarWidth * 0.5f;

            // 만약 인디케이터가 바의 정중앙에 오는 게 아니라 끝까지 딱 붙길 원하면 0으로 두세요.
            float halfIndicatorWidth = _indicator.rect.width * 0.5f;

            // 3. 핑퐁 계산 (이동 범위는 min~max 사이)
            float pingPong = Mathf.PingPong(progress, maxX - minX);
            float currentX = pingPong + minX;

            // 4. Clamp로 최종 위치 제한 (인디케이터 크기까지 고려하여 가둠)
            float clampedX = Mathf.Clamp(currentX, minX + halfIndicatorWidth, maxX - halfIndicatorWidth);

            // 5. 적용
            _indicator.anchoredPosition = new Vector2(clampedX, _indicator.anchoredPosition.y);
        }

        public void ResetCraftState()
        {
            _isLocked = false;
            _isCrafting = false;
            // 부모 바의 왼쪽 끝(-width * 0.5)으로 인디케이터 이동
            float currentBarWidth = _bar.rect.width;
            float minX = -currentBarWidth * 0.5f;
            float maxX = currentBarWidth * 0.5f;
            float halfIndicatorWidth = _indicator.rect.width * 0.5f;

            _indicator.anchoredPosition = new Vector2(minX + halfIndicatorWidth, _indicator.anchoredPosition.y);
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        //  외부 호출용 UI 갱신 메서드
        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

        public void UpdateGold(int gold) => _goldText.text = gold.ToString();
        public void UpdateRank(int rank) => _rankText.text = rank.ToString();
    }
}