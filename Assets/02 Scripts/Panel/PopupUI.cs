using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Won
{
    public class PopupUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image _leftImage;
        [SerializeField] private Image _rightImage; // 아이템이 표시될 이미지
        [SerializeField] private Button _confirmButton;
        
        [Header("Animation Settings")]
        private float _originalHeight;
        [SerializeField] private float _hight = 20f; // 둥둥 떠오르는 높이
        [SerializeField] private float _duration = 1f; // 애니메이션 시간

        [Header("Effects (Particles & Sound)")]
        [SerializeField] private ParticleSystem _chargingParticle; // 1. 몇 초간 반복/커지는 파티클
        [SerializeField] private ParticleSystem _successParticle;  // 2. 펑 터지는 성공 파티클
        
        [SerializeField] private AudioEventChannelSO _playChannel;
        [SerializeField] private AudioEventChannelSO _stopChannel;

        [SerializeField] private AudioCueSO _onChargingSO;
        [SerializeField] private AudioCueSO _onSuccessedSO;
        [SerializeField] private AudioCueSO _onFailedSO;
        [SerializeField] private AudioCueSO _buttonClickSO;


        [SerializeField] private float _delay = 1.9f; // 애니메이션 시간
        private Sprite _previousItemImage;
        private Sprite _currentItemImage;

        private Sequence _floatingSequence;
        private Sequence _changeSequence;
        private bool _isSuccess;

        private void Awake()
        {
            _confirmButton.onClick.AddListener(ClosePopup);
            _confirmButton.onClick.AddListener(() => _playChannel?.RaiseEvent(_buttonClickSO));

            _originalHeight = _rightImage.rectTransform.anchoredPosition.y;
        }

        private void OnDestroy()
        {
            _confirmButton.onClick.RemoveAllListeners();
        }

        private void OnDisable()
        {
            _floatingSequence?.Kill();
            _changeSequence?.Kill();

            // 파티클 초기화 (창이 중간에 강제로 꺼졌을 때를 대비)
            _chargingParticle?.gameObject.SetActive(false);
            _successParticle?.gameObject.SetActive(false);
        }

        public void SetUpPopupImage(ItemDataSO previousItem, ItemDataSO currentItem, bool isSuccess)
        {
            gameObject.SetActive(true);
            _isSuccess = isSuccess;

            _previousItemImage = previousItem.Icon;
            _currentItemImage = currentItem.Icon;

            _rightImage.sprite = _previousItemImage;

            _confirmButton.gameObject.SetActive(false);
            StartFloatingAnimation();
            // 2초 동안 기를 모으고 터지는 연출 시작
            StartChangingAnimation(_delay);
        }

        private void StartFloatingAnimation()
        {
            _floatingSequence?.Kill();

            Vector2 startPos = _rightImage.rectTransform.anchoredPosition;
            startPos.y = _originalHeight;
            _rightImage.rectTransform.anchoredPosition = startPos;

            // 2. Sequence 생성
            _floatingSequence = DOTween.Sequence();

            // 3. 원래 높이 -> (원래 높이 + _hight) 까지 올라갔다가 -> 다시 원래 높이로 돌아오는 Yoyo 반복
            _floatingSequence.Append(
                _rightImage.rectTransform.DOAnchorPosY(_originalHeight + _hight, _duration)
                .SetEase(Ease.InOutSine)
            )
            .SetLoops(-1, LoopType.Yoyo); // Yoyo: 끝까지 가면 다시 반대로 되감기 재생
        }

        private void StartChangingAnimation(float delay)
        {
            _changeSequence?.Kill();
            _changeSequence = DOTween.Sequence();

            // 1. [기 모으기] 처음에 징~ 하고 반복되는 파티클 재생
            _changeSequence.AppendCallback(() =>
            {
                _chargingParticle?.gameObject.SetActive(true);
                _playChannel?.RaiseEvent(_onChargingSO);
            });

            // 2. delay(예: 2초) 동안 파티클이 재생되도록 대기
            _changeSequence.AppendInterval(delay);

            // 3. [폭발 및 교체 시작] 기 모으기 중지 + 팡 터지는 파티클 및 사운드 재생
            _changeSequence.AppendCallback(() =>
            {
                _chargingParticle?.gameObject.SetActive(false);
            });

            // 4. 합성을 위해 아이템 이미지가 빠르게 쪼그라듦 (이때 폭발 파티클이 시선을 가려줌)
            _changeSequence.Append(_rightImage.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack));

            // 5. 쪼그라든 상태에서 보이지 않게 스프라이트 슬쩍 교체
            _changeSequence.AppendCallback(() =>
            {
                _rightImage.sprite = _currentItemImage;
                _successParticle?.gameObject.SetActive(true);
                if (_isSuccess)
                    _playChannel?.RaiseEvent(_onSuccessedSO);
                else
                    _playChannel?.RaiseEvent(_onFailedSO);
                
                _confirmButton.gameObject.SetActive(true);
            });

            // 6. 새로운 결과물로 띠용! 하고 튀어나오며 커짐
            _changeSequence.Append(_rightImage.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack));
        }

        private void ClosePopup()
        {
            _floatingSequence?.Kill();
            _changeSequence?.Kill();

            // 파티클 초기화 (창이 중간에 강제로 꺼졌을 때를 대비)
            _chargingParticle?.gameObject.SetActive(false);
            _successParticle?.gameObject.SetActive(false);

            gameObject.SetActive(false);
        }
    }
}