using UnityEngine;

namespace MonoPath
{
    public class AchievementPickup : MonoBehaviour
    {
        public string relicName = "Echo Shard";
        private Vector3 _startPos;
        private bool _collected;

        private void Start() => _startPos = transform.position;

        private void Update()
        {
            if (_collected) return;
            transform.position = _startPos + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.14f);
            transform.Rotate(0f, 0f, 45f * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected) return;
            if (other.GetComponent<PlayerController2D>() != null)
            {
                _collected = true;
                AudioManager.Instance?.PlayRelic();
                GameManager.Instance?.CollectRelic(relicName);
                Destroy(gameObject);
            }
        }
    }
}
