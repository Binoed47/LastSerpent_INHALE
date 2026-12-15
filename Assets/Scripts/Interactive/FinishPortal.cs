using UnityEngine;

namespace MonoPath
{
    public class FinishPortal : MonoBehaviour
    {
        private bool _triggered;

        private void Update()
        {
            transform.Rotate(0f, 0f, -30f * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered) return;
            if (other.GetComponent<PlayerController2D>() != null)
            {
                _triggered = true;
                GameManager.Instance?.OnLevelCompleted();
            }
        }
    }
}
