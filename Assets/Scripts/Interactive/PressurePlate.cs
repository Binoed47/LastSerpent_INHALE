using UnityEngine;

namespace MonoPath
{
    public class PressurePlate : MonoBehaviour
    {
        public GateDoor linkedGate;
        public SpriteRenderer plateRenderer;
        private int _pressCount;
        private Vector3 _basePos;

        private void Start()
        {
            _basePos = transform.position;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.isTrigger) return;
            _pressCount++;
            if (_pressCount == 1)
            {
                AudioManager.Instance?.PlaySwitch();
                transform.position = _basePos + Vector3.down * 0.08f;
                if (plateRenderer != null) plateRenderer.color = new Color(0.3f, 0.9f, 0.5f, 1f);
                linkedGate?.SetOpen(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.isTrigger) return;
            _pressCount = Mathf.Max(0, _pressCount - 1);
            if (_pressCount == 0)
            {
                transform.position = _basePos;
                if (plateRenderer != null) plateRenderer.color = new Color(0.96f, 0.65f, 0.14f, 1f);
                linkedGate?.SetOpen(false);
            }
        }
    }
}
