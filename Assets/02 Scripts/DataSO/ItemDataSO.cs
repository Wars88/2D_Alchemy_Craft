using UnityEngine;

namespace Won
{
    [CreateAssetMenu(fileName = "NewItemData", menuName = "ItemData")]
    public class ItemDataSO : ScriptableObject
    {
        [Header("기본 설정")]
        public int ItemID;              // 아이템 고유 ID
        public string ItemName;         // 이름
        public int Tier;                // 티어
        public int Price;               // 판매 가격
        public int UpgradeCost;         // 강화 비용

        [TextArea]
        public string Description;      // 도감 설명
        
        [Header("비주얼 요소")]           // 단계
        public Sprite Icon;             // 도트 이미지
        public GameObject Prefab;       // 생성할 프리팹   

        public float SuccessRate;
        public float PerfectBonus;
        public float IndicatorSpeed;
    }
}

