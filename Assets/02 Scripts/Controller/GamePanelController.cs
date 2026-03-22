using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Won
{
    public class GamePanelController : MonoBehaviour
    {
        [SerializeField] private ItemDatabase _itemDatabase;
        [SerializeField] private RuntimeDataSO _runtimeData;

        [SerializeField] private VoidEventChannelSO _onStartCraft;
        [SerializeField] private VoidEventChannelSO _onEndCraft;

        [SerializeField] private AudioEventChannelSO _playChannel;
        [SerializeField] private AudioEventChannelSO _stopChannel;

        [SerializeField] private AudioCueSO _castingSO;

        [SerializeField] private GamePanel _gamePanel;

        private bool _isCrafting = false;
        private float _timer = 0f;
        private float _speed;

        private void Awake()
        {
            _gamePanel.OnCraftStart += HandleCraftStart;
            _gamePanel.OnCraftEnd += HandleCraftEnd;
            _gamePanel.OnSell += HandleSell;
        }

        private void Start()
        {
            _runtimeData.CurrentItemId = 1;
            _runtimeData.Coin = 100;
            _gamePanel.UpdateRank(_runtimeData.CurrentItemId);
            _gamePanel.UpdateGold(_runtimeData.Coin);

            UpdateCraftButtonState();
        }

        private void OnEnable()
        {
            _runtimeData.OnDataChanged += UpdateCraftButtonState;
        }

        private void OnDisable()
        {
            _runtimeData.OnDataChanged -= UpdateCraftButtonState;
        }

        private void OnDestroy()
        {
            _gamePanel.OnCraftStart -= HandleCraftStart;
            _gamePanel.OnCraftEnd -= HandleCraftEnd;
            _gamePanel.OnSell -= HandleSell;
        }

        private void Update()
        {
            if (!_isCrafting) return;

            _timer += Time.deltaTime;
            float pro = _timer * _speed;
            _gamePanel.UpdateIndicatorPosition(pro);
        }

        private void UpdateCraftButtonState()
        {
            if (_isCrafting || _itemDatabase == null) return;

            var itemData = _itemDatabase.GetItemDataById(_runtimeData.CurrentItemId);
            if (itemData == null) return;

            // 돈이 충분한지 계산하여 패널에 전달
            bool canAfford = _runtimeData.Coin >= itemData.UpgradeCost;
            _gamePanel.SetCraftButtonInteractable(canAfford);
        }

        private void HandleCraftStart()
        {
            SetSuccessZone();
            _isCrafting = true;
            _timer = 0f;
            _onStartCraft?.RaiseEvent(); // 월드 이벤트
            _playChannel?.RaiseEvent(_castingSO);
        }

        private void HandleCraftEnd(bool isSuccess)
        {
            if (_itemDatabase == null)
                return;
            int currentItemId = _runtimeData.CurrentItemId;
            ItemDataSO itemData = _itemDatabase.GetItemDataById(currentItemId);

            if (itemData == null)
                return;

            _isCrafting = false;
            _gamePanel.ResetCraftState();

            float successRate = itemData.SuccessRate;
            successRate = isSuccess ? successRate + itemData.PerfectBonus : successRate;
            float success = UnityEngine.Random.Range(0f, 100f);

            _runtimeData.Coin -= itemData.UpgradeCost;
            _gamePanel.UpdateGold(_runtimeData.Coin);
            if (success <= successRate)
            {
                var previousItem = _itemDatabase.GetItemDataById(currentItemId);
                var nextItem = _itemDatabase.GetItemDataById(currentItemId + 1);

                _runtimeData.CurrentItemId = Math.Clamp(currentItemId + 1, 0, _itemDatabase.ItemDataCount);
                UIManager.Instance.ShowPopup(previousItem, nextItem, true);
            }
            else
            {
                var previousItem = _itemDatabase.GetItemDataById(currentItemId);
                var nextItem = _itemDatabase.GetItemDataById(1);

                _runtimeData.CurrentItemId = 1; // 실패 시 아이템1로 초기화
                UIManager.Instance.ShowPopup(previousItem, nextItem, false);
            }

            _gamePanel.UpdateRank(_runtimeData.CurrentItemId);
            _onEndCraft?.RaiseEvent(); // 월드 이벤트
            _stopChannel?.RaiseEvent(_castingSO);
        }

        // CraftButton 누를 때 호출
        private void SetSuccessZone()
        {
            if (_itemDatabase == null)
                return;

            var currentItemId = _runtimeData.CurrentItemId;
            var itemData = _itemDatabase.GetItemDataById(currentItemId);

            if (itemData == null)
                return;

            _speed = itemData.IndicatorSpeed;
            float ranCenter = UnityEngine.Random.Range(0.2f, 0.8f);
            _gamePanel.SetSuccessZone(ranCenter);
        }

        private void HandleSell()
        {
            if (_itemDatabase == null)
                return;

            var currentItemId = _runtimeData.CurrentItemId;
            var itemData = _itemDatabase.GetItemDataById(currentItemId);

            if (itemData == null)
                return;

            UIManager.Instance.ShowConfirmPopup(Constants.SellText, () =>
            {
                int price = itemData.Price;
                _runtimeData.Coin += price;
                _runtimeData.CurrentItemId = 1; // 아이템1로 초기화

                _gamePanel.UpdateRank(_runtimeData.CurrentItemId);
                _gamePanel.UpdateGold(_runtimeData.Coin);

                // 월드 렌더러를 1레벨(기본 템)로 강제 업데이트하기 위해 크래프팅 종료 이벤트를 한 번 발동시킴
                _onEndCraft?.RaiseEvent();
            });
        }
    }
}