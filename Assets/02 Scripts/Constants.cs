using UnityEngine;

namespace Won
{
    public static class Constants
    {
        public static readonly int CatWalk = Animator.StringToHash("IsWalk");
        public static readonly int IsCrafting = Animator.StringToHash("IsCrafting");

        public enum CatState
        {
            Rest,
            Walk
        }

        public enum AudioGroupType
        {
            BGM,
            SFX
        }

        public static string SlotControllerName = "SlotController";
        public static string AlchemistCastingName = "AlchemistCasting";
        public static string CraftControllerName = "CraftController";
        public static string GamePanelName = "GamePanel";

        public static string SellText = "정말 판매하시겠습니까?";
    
    }
}