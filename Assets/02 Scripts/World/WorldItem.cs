using DG.Tweening;
using UnityEngine;

namespace Won
{
    public class WorldItem : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        [SerializeField] private float _hight = 0.5f;
        [SerializeField] private float _duration = 1f;

        [SerializeField] private Sprite _itemSprite;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();

            transform.DOMoveY(transform.position.y + _hight, _duration).SetLoops(-1, LoopType.Yoyo);
        }

        private void ChangeSprite(ItemDataSO itemData)
        {
            if (_spriteRenderer == null || itemData == null)
                return;

            _spriteRenderer.sprite = itemData.Icon;
        }

    }
}