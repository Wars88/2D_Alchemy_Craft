using UnityEngine;
using static Won.Constants;

namespace Won
{
    public class AlchemistCasting :MonoBehaviour
    {
        private Animator _animator;
        
        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void StartCastingAnimation()
        {
            if (_animator == null)
                return;

            _animator.SetBool(IsCrafting, true);
        }

        public void EndCastingAnimation()
        {
            if (_animator == null)
                return;

            _animator.SetBool(IsCrafting, false);
        }
    }
}