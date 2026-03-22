using UnityEngine;
using static Won.Constants;

namespace Won
{
     [CreateAssetMenu(menuName = "Create AudioCueData")]
    public class AudioCueSO : ScriptableObject
    {
        [Header("음원 파일")]
        public AudioClip Clip;
            
        [Header("오디오 설정")]
        public AudioGroupType GroupType = AudioGroupType.SFX; // 기본은 효과음
            
        [Range(0f, 1f)]
        public float Volume = 1f; // 소리 크기
            
        [Range(0.1f, 3f)]
        public float Pitch = 1f; // 소리 높낮이 (살짝 랜덤 주면 타격감이 좋아짐)

        [Header("루프(반복) 여부")]
        public bool IsLoop = false;
    }
}

