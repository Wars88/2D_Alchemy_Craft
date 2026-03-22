using DG.Tweening;
using UnityEngine;

namespace Won
{
    public class WorldController : MonoBehaviour
    {
        private const string WorldControllerName = "WorldController";
        [SerializeField] private RuntimeDataSO _runtimeData;
        [SerializeField] private ItemDatabase _itemDatabase;
        [SerializeField] private AlchemistCasting _alchemistCasting;
        [SerializeField] private SpriteRenderer _worldItemRenderer;

        [SerializeField] private VoidEventChannelSO _onStartCraft;
        [SerializeField] private VoidEventChannelSO _onEndCraft;

        [SerializeField] private float _height = 0.5f;
        [SerializeField] private float _duration = 1f;

        private GameObject _currentSpawnedPrefab; // 현재 생성되어 있는 프리팹을 기억할 변수
        private float _startY; // 아이템의 원래 Y 위치를 기억할 변수


        private void Awake()
        {
            _onStartCraft?.Subscribe(HandleStartCraft, WorldControllerName);
            _onEndCraft?.Subscribe(HandleEndCraft, WorldControllerName);

            if (_worldItemRenderer != null)
            {
                _startY = _worldItemRenderer.transform.localPosition.y;
            }
        }

        private void Start()
        {
            HandleEndCraft();
        }

        private void OnDestroy()
        {
            _onStartCraft?.Unsubscribe(HandleStartCraft, WorldControllerName);
            _onEndCraft?.Unsubscribe(HandleEndCraft, WorldControllerName);
        }

        private void HandleStartCraft()
        {
            _alchemistCasting.StartCastingAnimation();
        }

        private void HandleEndCraft()
        {
            if (_itemDatabase == null || _runtimeData == null)
                return;

            int currentItemId = _runtimeData.CurrentItemId;
            ItemDataSO itemData = _itemDatabase.GetItemDataById(currentItemId);

            if (itemData == null)
                return;

            if (_worldItemRenderer != null)
            {
                _worldItemRenderer.transform.DOKill(); 
                
                // 위치를 원래 높이로 되돌림 (X와 Z는 그대로 유지)
                _worldItemRenderer.transform.localPosition = new Vector3(
                    _worldItemRenderer.transform.localPosition.x, 
                    _startY, 
                    _worldItemRenderer.transform.localPosition.z
                );

                // ==== [2. 기존 프리팹 삭제 및 새 프리팹 생성] ====
                if (_currentSpawnedPrefab != null)
                {
                    Destroy(_currentSpawnedPrefab); 
                }

                _worldItemRenderer.sprite = itemData.Icon;

                if (itemData.Prefab != null)
                {
                    _currentSpawnedPrefab = Instantiate(itemData.Prefab, _worldItemRenderer.transform);
                    _currentSpawnedPrefab.transform.localPosition = Vector3.zero; // 영점 맞추기
                }

                // ==== [3. 위아래 둥둥 애니메이션 다시 시작] ====
                // 원래 위치(_startY)에서 위로 0.5만큼, 1초 동안, 부드럽게(InOutSine), 무한 반복(Yoyo)
                _worldItemRenderer.transform.DOLocalMoveY(_startY + _height, _duration)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine); 
            }
            
            _alchemistCasting.EndCastingAnimation();
        }
    }
}