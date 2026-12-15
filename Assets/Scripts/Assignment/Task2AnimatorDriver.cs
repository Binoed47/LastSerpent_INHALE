using UnityEngine;
using UnityEngine.InputSystem;

namespace MonoPath
{
    [RequireComponent(typeof(Animator))]
    public class Task2AnimatorDriver : MonoBehaviour
    {
        private Animator _animator;
        private bool _isSpinning;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || _animator == null) return;

            if (kb.spaceKey.wasPressedThisFrame || kb.digit1Key.wasPressedThisFrame)
            {
                _animator.SetTrigger("TriggerAttack");
            }

            if (kb.digit2Key.wasPressedThisFrame)
            {
                _isSpinning = !_isSpinning;
                _animator.SetBool("IsSpinning", _isSpinning);
            }
        }

        /// <summary>
        /// Invoked by the AnimationEvent on Task2_Attack.anim.
        /// </summary>
        public void OnAttackPeakEvent()
        {
            Debug.Log("[Task2 AnimationEvent] OnAttackPeakEvent called!");
        }
    }
}
